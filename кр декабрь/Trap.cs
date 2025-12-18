using System;

namespace кр_декабрь
{
    internal class Trap : GameObject, IInteractable, IDamageable
    {
        private int damage;

        public int Damage
        {
            get { return damage; }
        }

        public Trap(int damage, string name) : base(name)
        {
            this.damage = damage;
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
                return "Inactive";

            player.hp -= damage;
            return $"Получено урона: {Damage}. У игрока осталось HP: {player.Hp}";
        }

        public void ApplyDamage(int amount)
        {
            Disable();
            Console.WriteLine("The trap is broken");
        }

        public override string Info()
        {
            return $"Дверь - {Name}, идентификатор - {Id}, активна - {IsActive}";
        }
    }
}
