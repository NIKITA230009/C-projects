using System;
using System.Threading.Tasks;
using GTranslate.Translators;

namespace MyTranslatorProject
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("🌍 Переводчик GTranslate запущен!");
            Console.WriteLine("==================================\n");
            
            try
            {
                // 1. Создаем экземпляр переводчика Google
                var translator = new GoogleTranslator();
                Console.WriteLine("✅ Переводчик инициализирован\n");
                
                // 2. Основной текст для перевода
                string originalText = "Hello world! Programming is amazing!";
                Console.WriteLine($"📝 Оригинальный текст: {originalText}");
                
                // 3. Переводим на разные языки
                Console.WriteLine("\n🔁 Начинаем перевод...");
                
                // Английский → Испанский
                var resultEs = await translator.TranslateAsync(originalText, "es", "en");
                Console.WriteLine($"\n🇪🇸 Испанский: {resultEs.Translation}");
                
                // Английский → Русский
                var resultRu = await translator.TranslateAsync(originalText, "ru", "en");
                Console.WriteLine($"🇷🇺 Русский: {resultRu.Translation}");
                
                // Английский → Немецкий
                var resultDe = await translator.TranslateAsync(originalText, "de", "en");
                Console.WriteLine($"🇩🇪 Немецкий: {resultDe.Translation}");
                
                // Английский → Французский
                var resultFr = await translator.TranslateAsync(originalText, "fr", "en");
                Console.WriteLine($"🇫🇷 Французский: {resultFr.Translation}");
                
                // 4. Дополнительная информация
                Console.WriteLine("\n📊 Детали перевода:");
                Console.WriteLine($"   • Язык оригинала: {resultEs.SourceLanguage}");
                Console.WriteLine($"   • Язык перевода: {resultEs.TargetLanguage}");
                Console.WriteLine($"   • Сервис: {resultEs.Service}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Ошибка: {ex.Message}");
                Console.WriteLine("🔧 Проверьте подключение к интернету");
            }
            
            Console.WriteLine("\n🎯 Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}