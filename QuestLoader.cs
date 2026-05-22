using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace ControlRab2
{
    class QuestLoader
    {
        public void CreateFile(string path)
        {
            string content =
                "Find Sword;Active;100\n" +
                "Defeat Boss;Locked;500\n" +
                "Talk to NPC;Completed;50\n" +
                "Collect Herbs;Active;30\n" +
                "Open Gate;Locked;200\n" +
                "Save Village;Active;300\n" +
                "Find Secret Room;Completed;150\n" +
                "Kill Dragon;Locked;1000\n";

            File.WriteAllText(path, content);
        }

        public async Task LoadAsync(string path, Storage<Quest> storage)
        {
            Console.WriteLine($"Загрузка квестов файла {path}");

            string[] lines = await Task.Run(() => File.ReadAllLines(path));

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length != 3)
                    continue;

                string name = parts[0].Trim();
                string status = parts[1].Trim();
                if (!int.TryParse(parts[2].Trim(), out int reward))
                    continue;
                var quest = new Quest(name, status, reward);
                storage.Add(quest);
            }
        }
    }
}
