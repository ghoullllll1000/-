namespace кр_декабрь
{
    internal class Player
    {
        public int hp;
        private bool hasAccessCard;
        public int lastCheckpointId;

        public int Hp
        {
            get { return hp; }
        }

        public bool HasAccessCard
        {
            get { return hasAccessCard; }
        }

        public int LastCheckpointId
        {
            get { return lastCheckpointId; }
        }

        public Player(int hp, bool hasAccessCard, int lastCheckpointId)
        {
            this.hp = hp;
            this.hasAccessCard = hasAccessCard;
            this.lastCheckpointId = lastCheckpointId;
        }
    }
}
