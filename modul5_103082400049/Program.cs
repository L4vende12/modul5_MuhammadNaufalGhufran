using System;
using System.Collections.Generic;

// --- BAGIAN TOP-LEVEL STATEMENTS (Taruh paling atas) ---
// Implementasi untuk NIM berakhiran 9 (long)
Penjumlahan jumlah = new Penjumlahan();

// Menggunakan 2-digit NIM: 10, 30, dan 82
long input1 = 10L;
long input2 = 30L;
long input3 = 82L;

jumlah.JumlahTigaAngka<long>(input1, input2, input3);

// --- BAGIAN DEKLARASI CLASS (Taruh di bawah) ---
public class Penjumlahan
{
    public void JumlahTigaAngka<T>(T angka1, T angka2, T angka3)
    {
        dynamic a = angka1;
        dynamic b = angka2;
        dynamic c = angka3;
        Console.WriteLine(a + b + c);
    }
}

public class SimpleDataBase<T>
{
    private List<T> storedData;
    private List<DateTime> inputDates;

    public SimpleDataBase()
    {
        storedData = new List<T>();
        inputDates = new List<DateTime>();
    }

    public void AddNewData(T data)
    {
        storedData.Add(data);
        inputDates.Add(DateTime.Now);
    }

    public void PrintAllData()
    {
        for (int i = 0; i < storedData.Count; i++)
        {
            Console.WriteLine($"Data {i + 1} berisi: {storedData[i]}, yang disimpan pada waktu UTC: {inputDates[i]}");
        }
    }
}