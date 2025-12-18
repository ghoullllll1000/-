using System;
using System.Collections.Generic;

namespace кр_декабрь
{
    internal class Scene
    {
        private List<GameObject> Objects;

        public Scene()
        {
            Objects = new List<GameObject>();
        }

        public void AddObjects(GameObject obj)
        {
            Objects.Add(obj);
        }
        public void PrintAll()
        {
            if (Objects.Count == 0)
            {
                Console.WriteLine("Список пуст");
            }
            
            for (int i = 0;  i < Objects.Count; i++)
            {
                Console.WriteLine(Objects[i].Info());
            }
        }
    }
}
