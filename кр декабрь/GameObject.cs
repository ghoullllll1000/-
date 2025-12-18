using System;

namespace кр_декабрь
{
    internal abstract class GameObject
    {
        private static int nextid = 0;
        private int id = 10;
        private string name;
        private bool isActive;

        public int Id
        {
            get { return id; }
        }

        public string Name
        {
            get { return name; }
        }

        public bool IsActive
        {
            get;
            protected set;
        }

        public GameObject(string name)
        {
            this.name = name;
            this.id = nextid++;
        }

        public abstract void Enable();

        public abstract void Disable();

        public abstract string Info();
    }
}
