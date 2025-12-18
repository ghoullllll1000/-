using System;

namespace кр_декабрь
{
    internal class Checkpoint : GameObject, IInteractable
    {
        public Checkpoint(string name) : base(name)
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

        public string Interact(Player player)
        {
            if (!IsActive)
            {
                return "Inactive";
            }

            player.lastCheckpointId = Id;
            Enable();
            return "Checkpoint saved";
        }

        public override string Info()
        {
            return $"Checkpoint - {Name}, идентификатор - {Id}, активна - {IsActive}";
        }
    }
}
