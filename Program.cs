using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlRab2
{
    delegate void GameEvent<T>(T item);
    class Program
    {

        static async Task Main(string[] args)
        {
            var storage = new Storage<Quest>();
            storage.OnLoaded += quest => Console.WriteLine($"Лоадим квесты {quest}");
            storage.OnSelected += quest => Console.WriteLine($"Селектед квест {quest}");
            var loader = new QuestLoader();
            loader.CreateFile("quests.txt");
            await loader.LoadAsync("quests.txt", storage);

            Console.WriteLine("Загрузка завершена");
            var activeFilter = new ActiveFilter();
            var lazyActive = storage.LazyFilter(activeFilter);

            Console.WriteLine("Выборка активных квестов");
            Console.WriteLine("Квесты до перебора");
            Console.WriteLine("Перебор активных квестов");
            foreach (var quest in lazyActive)
            {
                Console.WriteLine($"Актив квест - {quest}");
            }

            Console.WriteLine();

            Console.WriteLine("Экспенсив квесты");
            var expensiveFilter = new ExpensiveFilter();
            foreach (var quest in storage.LazyFilter(expensiveFilter))
            {
                Console.WriteLine($"Экспенсив квест {quest}");
            }
        }
        
    }
}
