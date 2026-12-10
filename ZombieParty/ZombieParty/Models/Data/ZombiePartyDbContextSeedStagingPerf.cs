namespace ZombieParty.Models.Data
{
    public class ZombiePartyDbContextSeedStagingPerf : ZombiePartyDbContextSeedDev //Parce que la classe Dev possède déjà toute la logique pour générer des données aléatoires.
    {
        public ZombiePartyDbContextSeedStagingPerf(ILogger<ZombiePartyDbContextSeed> logger, ZombiePartyDbContext context) : base(logger, context)
        {
            this.numberZombieType = 1000;
            this.numberZombie = 1000;
            this.numberWeapon = 1000;
        }
    }

}
