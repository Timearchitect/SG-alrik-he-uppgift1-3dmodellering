class WeaponInventory
{


    public static void Main(string[] args)
    {


        System.Console.WriteLine("WEAPON INVENTORY!!!");

        Weapon dagger = new Weapon(5, 0.1f, 120);
        Weapon sword = new Weapon(20, 1.1f, 1200);
        Weapon longsword = new Weapon(50, 2.5f, 2200);

        int[] arrayAvSiffror = { 1, 2, 3, 45 };
        string[] arrayOFStrings = { "hejs", "Alrik" };
        //index                  0       1       2          3
        Weapon[] inventory = { dagger, sword, longsword, longsword };

        System.Console.WriteLine("Your inventory has: " + inventory.Length + " in bagsize");
        // System.Console.WriteLine( $" Weapon { 1 } the damage is: {inventory[0].damage }  AttackSpeed is :{inventory[0].attackSpeed }  & price is:  {inventory[0].price }   " );
        for (int i = 0; i < inventory.Length; i++)
        {
            if (i == 3) System.Console.WriteLine($" Weapon {i} --- takes 1 extra bag slot");
            else System.Console.WriteLine($" Weapon {i + 1} the damage is: {inventory[i].damage}  AttackSpeed is :{inventory[i].attackSpeed}  & price is:  {inventory[i].price}g   ");

        }
    }

    public class Weapon
    {
        public int damage = 10;
        public float attackSpeed = 0.2f;
        public int price = 100;

        public Weapon(int dmg, float attackSpeed, int price)
        {
            damage = dmg;
            this.attackSpeed = attackSpeed;
            this.price = price;
        }
    }



}