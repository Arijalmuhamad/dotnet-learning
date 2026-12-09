
// DAY 01
// fungsi dari console.writeLine adalah mencetak satu line ke console
Console.WriteLine("Hello, World!");

// fungsi dari console.write adalah mencetak tanpa baris ke console
Console.Write("hello");
Console.Write("world");
Console.WriteLine();


//DAY 02

// A1 Hitung rata-rata 5 angka yang dimasukkan lewat Console.ReadLine, tangani input bukan angka
int angka1 = Convert.ToInt32(Console.ReadLine());
int angka2 = Convert.ToInt32(Console.ReadLine());
int angka3 = Convert.ToInt32(Console.ReadLine());
int angka4 = Convert.ToInt32(Console.ReadLine());
int angka5 = Convert.ToInt32(Console.ReadLine());

// formulasi hasil
int average = (angka1 + angka2 + angka3 + angka4 + angka5) / 5;

// tampilkan hasil
Console.WriteLine("hasil : " + average);


// A2 FizzBuzz untuk angka 1–30
for (int i = 0; i < 30; i++)
{
  if (i % 3 == 0 && i % 5 == 0)
  {
    Console.WriteLine("FizzBuzz");
  }
  else if (i % 3 == 0)
  {
    Console.WriteLine("Fizz");
  }
  else if (i % 5 == 0)
  {
    Console.WriteLine("Buzz");
  }
  else
  {
    Console.WriteLine(i);
  }
}

// A3 Cek apakah sebuah bilangan prima, tulis sebagai method

int nilai = 3;
public bool isBilanganPrima(int nilai)
{
  if (nilai <= 1) return false;
  if (nilai <= 3) return false;
  if (n % 2 == 0 || n % 3 == 0) return false;

  // TODO: lupa detail selanjutnya
}

Console.WriteLine(isBilanganPrima);


// A4	Method yang membalik sebuah string tanpa Array.Reverse atau LINQ
// blank tidak ada gambaran / lupa

// A5	Hitung frekuensi tiap kata dalam sebuah kalimat memakai Dictionary
// blank tidak ada gambaran / lupa

// A6	Minta angka lewat TryParse dan ulangi sampai valid, lalu cetak kuadratnya
// blank tidak ada gambaran / lupa
