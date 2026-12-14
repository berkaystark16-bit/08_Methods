using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region void Metotlar
            //()
            //Geriye Değer DÖndürmeyen Metotlar
            //customer--> Listele, ekle,sil, güncelle

            //void CustomerList() 
            //{
            //    Console.WriteLine("Ali Yılmaz");
            //    Console.WriteLine("Ahmet Demir");
            //    Console.WriteLine("Mehmet Kaya");
            //    Console.WriteLine("Ayşe Yılmaz");
            //}
            //CustomerList();
            //CustomerList();
            //CustomerList();
            //CustomerList();


            //void sum()
            //{
            //    int x = 1;
            //    int y = 2;
            //    int z = x + y;
            //    Console.WriteLine(z);
            //}
            //sum();








            #endregion

            #region Geriye Değer Döndürmeyen String Parametreli Metotlar

            //void WriteMethod(string customerName)
            //{
            //    Console.WriteLine(customerName);

            //}
            //WriteMethod("Mehmet Yıldırım");


            //void customerCard(string name, string surName)
            //{
            //    Console.WriteLine("Müşteri: "+name +" " + surName);

            //}

            //customerCard("Mehmet", "Yıldız");
            //customerCard("Ayşegül", "Yıldız");


            #endregion

            #region Geriye Değer Döndürmeyen int Parametreli Metotlar

            //void sum(int number1,int number2,int number3)
            //{
            //    int result = number1 + number2 + number3;
            //    Console.WriteLine(result);
            //}
            //sum(4, 5, 6);






            #endregion

            #region Geriye Değer Gönderen Metotlar

            //string CustomerName()
            //{
            //    return "Buse Yıldız";
            //}

            //CustomerName();

            //string StudentCard()
            //{
            //    string name = "Ali";
            //    string surname = "Kaya";
            //    return name + " " + surname;   

            //}

            //Console.WriteLine(StudentCard());




            #endregion

            #region Geriye Değer Gönderen String Parametreli Metotlar

            //string countryCard(string countryName,string capital,string flagColor)
            //{
            //    string cardInfo = "Ülke: " + countryName + "-Başkent: " + capital + "- Bayrak Rengi " + flagColor;
            //    return cardInfo;
            //}
            //string x, y, z;
            //Console.Write("Ülke Adını Giriniz: ");
            //x=Console.ReadLine();

            //Console.Write("Başkenti Giriniz: ");
            //y=Console.ReadLine();

            //Console.Write("Bayrak Rengini Giriniz : ");
            //z=Console.ReadLine();

            //Console.WriteLine(countryCard(x, y, z));

            //Console.WriteLine(countryCard("Türkiye", "Ankara", "Kırmızı-Beyaz"));






            #endregion

            #region Geriye Değer Gönderen Int Parametreli Metotlar

            //int sum(int number1 , int number2)
            //{
            //    int result = number1 + number2;
            //    return result;
            //}
            //Console.WriteLine(sum(45,98));
            //Console.WriteLine(sum(36,25));
            //Console.WriteLine(sum(44,36));
            //Console.WriteLine(sum(14,20));




            #endregion

            #region Örnek Uygulama

            //string ExamResult(string student , int exam1, int exam2,int exam3)
            //{
            //    int result = (exam1 + exam2 + exam3) / 3;
            //        if (result >= 50)
            //    {
            //        return student + " isimli öğrenci sınavı geçti " + "Ortalama: " + result;

            //    }
            //    else
            //    {
            //        return student + " isimli öğrenci sınavı geçemedi " + "Ortalama:  " + result;
            //    }
            //}
            //Console.WriteLine(ExamResult("Ali" , 25,41,55));
            //Console.WriteLine(ExamResult("Ayşe" , 36,88,33));
            
            #endregion

            Console.Read();


        }
    }
}
