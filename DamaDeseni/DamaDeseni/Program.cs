//Hocam ne yaptığımızı hatırlamıyorum dosyayıda bulamadım sanırım böyle bir şeydi hatırladığım kadarıyla yaptım
int satirSayisi;

Console.Write("Satır sayısını girin: ");

while (!int.TryParse(Console.ReadLine(), out satirSayisi) || satirSayisi <= 0)
{
    Console.WriteLine("Lütfen pozitif bir sayı giriniz!");
    Console.Write("Satır sayısını girin: ");
}

char karakter1;

Console.Write("Birinci karakteri girin: ");
string giris1 = Console.ReadLine();

while (giris1.Length != 1)
{
    Console.WriteLine("Lütfen tek bir karakter giriniz!");
    Console.Write("Birinci karakteri girin: ");
    giris1 = Console.ReadLine();
}

karakter1 = giris1[0];

char karakter2;

Console.Write("İkinci karakteri girin: ");
string giris2 = Console.ReadLine();

while (giris2.Length != 1)
{
    Console.WriteLine("Lütfen tek bir karakter giriniz!");
    Console.Write("İkinci karakteri girin: ");
    giris2 = Console.ReadLine();
}

karakter2 = giris2[0];

for (int i = 1; i <= satirSayisi; i++)
{
    for (int j = 1; j <= satirSayisi; j++)
    {
        if (i % 2 == 1)
        {
            Console.Write(karakter2 + " ");
        }
        else
        {
            Console.Write(karakter1 + " ");
        }
    }

    Console.WriteLine();
}