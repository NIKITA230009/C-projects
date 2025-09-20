﻿using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Python.Runtime;

namespace TranslationServices
{
    public interface ITranslationService
    {
        string Translate(string text, string fromLang, string toLang);
        List<string> GetAvailableLanguages();
    }

    public static class TranslationServiceFactory
    {
        private static PythonService _pythonService;
        private static ITranslationService _translationService;

        public static ITranslationService GetTranslationService()
        {
            if (_pythonService == null)
            {
                _pythonService = new PythonService();
                _pythonService.Initialize();
                
                var argosService = new ArgosTranslationService(_pythonService);
                _translationService = new CachedTranslationService(argosService);
            }

            return _translationService;
        }

        public static void Shutdown()
        {
            (_translationService as IDisposable)?.Dispose();
            _pythonService?.Dispose();
        }
    }

    public class CachedTranslationService : ITranslationService
    {
        private readonly ITranslationService _translationService;
        private readonly Dictionary<string, string> _translationCache = new();
        private readonly object _cacheLock = new();
        private const int MaxCacheSize = 1000;

        public CachedTranslationService(ITranslationService translationService)
        {
            _translationService = translationService;
        }

        public string Translate(string text, string fromLang, string toLang)
        {
            if (string.IsNullOrEmpty(text)) return text;

            var cacheKey = $"{fromLang}_{toLang}_{text}";

            lock (_cacheLock)
            {
                if (_translationCache.TryGetValue(cacheKey, out var cachedTranslation))
                {
                    return cachedTranslation;
                }

                if (_translationCache.Count >= MaxCacheSize)
                {
                    _translationCache.Clear();
                }
            }

            var translation = _translationService.Translate(text, fromLang, toLang);

            lock (_cacheLock)
            {
                _translationCache[cacheKey] = translation;
            }

            return translation;
        }

        public List<string> GetAvailableLanguages()
        {
            return _translationService.GetAvailableLanguages();
        }
    }

    public class ArgosTranslationService : ITranslationService, IDisposable
    {
        private readonly PythonService _pythonService;

        public ArgosTranslationService(PythonService pythonService)
        {
            _pythonService = pythonService;
        }

        public string Translate(string text, string fromLang, string toLang)
        {
            using (Py.GIL())
            {
                try
                {
                    dynamic translateModule = Py.Import("argostranslate.translate");
                    return translateModule.translate(text, fromLang, toLang);
                }
                catch (PythonException ex)
                {
                    Console.WriteLine($"Translation error: {ex.Message}");
                    return text;
                }
            }
        }

        public List<string> GetAvailableLanguages()
        {
            using (Py.GIL())
            {
                try
                {
                    dynamic package = Py.Import("argostranslate.package");
                    var packages = package.get_available_packages();
                    
                    var languages = new List<string>();
                    foreach (var pkg in packages)
                    {
                        languages.Add($"{pkg.from_code}->{pkg.to_code}");
                    }
                    return languages;
                }
                catch (PythonException ex)
                {
                    Console.WriteLine($"Failed to get languages: {ex.Message}");
                    return new List<string>();
                }
            }
        }

        public void Dispose()
        {
            _pythonService?.Dispose();
        }
    }

    public class PythonService : IDisposable
    {
        private IntPtr _threadState;
        private bool _isInitialized = false;

        public void Initialize()
        {
            if (_isInitialized) return;

            try
            {
                var installPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "python");
                Environment.SetEnvironmentVariable("PATH", installPath, EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("PYTHONHOME", installPath, EnvironmentVariableTarget.Process);
                Environment.SetEnvironmentVariable("PYTHONPATH", $"{installPath}\\Lib", EnvironmentVariableTarget.Process);

                PythonEngine.Initialize();
                _threadState = PythonEngine.BeginAllowThreads();
                
                InstallArgosTranslate();
                
                _isInitialized = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Python init failed: {ex.Message}");
                throw;
            }
        }

        private void InstallArgosTranslate()
        {
            using (Py.GIL())
            {
                try
                {
                    dynamic pip = Py.Import("pip");
                    pip.main(new[] { "install", "argostranslate" }.ToPython());
                }
                catch (PythonException ex)
                {
                    Console.WriteLine($"Failed to install Argos: {ex.Message}");
                    throw;
                }
            }
        }

        public void Dispose()
        {
            if (_isInitialized)
            {
                PythonEngine.EndAllowThreads(_threadState);
                PythonEngine.Shutdown();
                _isInitialized = false;
            }
        }
    }
}