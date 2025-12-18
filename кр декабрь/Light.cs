using System;

namespace кр_декабрь
{
    internal class Light : GameObject, ITriggerable
    {
        private bool isOn = true;

        public Light(string name) : base(name)
        {
        }

        public override void Enable()
        {
            IsActive = true;
            Console.WriteLine("Active");
        }
        public override void Disable()
        {
            IsActive = false;
            Console.WriteLine("Inactive");
        }
        public void Trigger()
        {
            if (!IsActive)
            {
                Console.WriteLine("The light is off");
                return;
            }
            isOn = !isOn;
        }

        public override string Info()
        {
            return $"Cвет - {Name}, идентификатор - {Id}, активна - {IsActive}, включен - {isOn}";
        }
    }
}
