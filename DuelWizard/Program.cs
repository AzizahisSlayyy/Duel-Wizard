Wizard wizardra = new Wizard("Wizard Aira", 20);
Wizard wizardsb = new Wizard("WIzard Mita", 30);

Console.WriteLine("Permainan Dimulai!! \n");
wizardra.ShowStats();
wizardsb.ShowStats();

wizardra.Attack(wizardsb);
wizardsb.Attack(wizardra);
wizardra.Attack(wizardsb);

Console.WriteLine("Permainan Berakhir! \n");
wizardra.ShowStats();
wizardsb.ShowStats();


if (wizardsb.Energy > wizardra.Energy)
{
    Console.WriteLine($"{wizardra.Nama} memenangkan duel!");
}
else
{
    Console.WriteLine($"{wizardsb} memenangkan duel! ");
}

public class Wizard
{

    //deklarasi field
    public string Nama;
    public int Energy;
    public int Damage;

    //deklarasi constructor
    public Wizard(string name, int damage)
    {
        Nama = name;
        Energy = 100;
        Damage = damage;


    }

    public void ShowStats()
    {
        Console.WriteLine("Statistik Wizard");
        Console.WriteLine($"Nama: {Nama}, Energi: {Energy} \n");
    }

    public void Attack(Wizard wizardLawanObj)
    {
        //mengurangi energy wizard lawan object sebesar damage dari object ini
        wizardLawanObj.Energy -= Damage;
        Console.WriteLine($"{Nama} menyerang {wizardLawanObj.Nama}");
        Console.WriteLine($"Sisa Energy {wizardLawanObj.Nama} adalah {wizardLawanObj.Energy}");
    }

    public void Heal()
    {
        Energy += 5;

        if (Energy <= 100)
        {
            Console.WriteLine($"{Nama} melakukan heal! Energy meningkat");
        }
        else
        {
            Console.WriteLine("Sudahmencapai energi maksimal");
        }
    }

}

