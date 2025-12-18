using System;

namespace кр_декабрь
{
    internal class Door: GameObject, IInteractable
    {
        private bool requiredAccess;

        public Door(string  name, bool requiredAccess) : base(name)
        {
            this.requiredAccess = requiredAccess;
        }

        public override void Enable()
        {
            IsActive = true;
            requiredAccess = false;
            Console.WriteLine("Door opened");
        }
        public override void Disable()
        {
            IsActive = false;
            requiredAccess = true;
            Console.WriteLine("Access denied");
        }
        public string Interact(Player player)
        {
            if (requiredAccess || player.HasAccessCard)
            {
                return "Door opened";
            }
            else
            {
                return "Access denied";
            }
        }

        public override string Info()
        {
            return $"Дверь - {Name}, идентификатор - {Id}, активна - {IsActive}, требуемый доступ - {requiredAccess}";
        }

    }
}
