using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CSharpMix_SystemUrzadzenElektr
{
    internal class Program
    {

        abstract class ElectronicDevice
        {
            string Name {  get; set; }
            bool IsOn { get; set; }

            string Type { get; set; }

            public ElectronicDevice(string n, bool ison, string type)
            {
                Name = n;
                IsOn = ison;
                Type = type;
            }


            /////// Getter ////////
            public string GetName()
            {
                return Name;
            }

            public bool GetIsOn()
            {
                return IsOn;
            }

            public string GetType()
            {
                return Type; ;
            }
            ///////////////////////


            public void TurnItOn()
            {
                IsOn = true;
            }


            public void TurnItOff()
            {
                IsOn = false;
            }


            



            ///////// VIRTUAL ////////
            public virtual void ShowStatus()
            {
                Console.WriteLine($"Urządzenie jest {(GetIsOn() ? "włączone" : "wyłączone")}");
            }


            //////// ABSTRACT ///////
            public abstract void PerformMaintenance();

        }


        class Smartphone : ElectronicDevice
        {
            int BatteryLevel { get; set; }

            int Memory {  get; set; }

            public Smartphone(string name,bool ison, string type, int battery, int mem): base(name,ison,type)
            {
                BatteryLevel = battery;
                Memory = mem;
            }

            /////// Gettery ///////
            public int GetBatteryLevel()
            {
                return BatteryLevel;
            }

            public int GetMemory()
            {
                return Memory;
            }
            /////////////////////////



            ////////// OVERRIDE //////////
            public override void ShowStatus()
            {
                Console.WriteLine(
                    $"{GetName().PadRight(30)}" +
                    $"{(GetIsOn() ? "włączony".PadRight(20) : "wyłączony".PadRight(20))}" +
                    $"{GetBatteryLevel().ToString().PadRight(20)}" +
                    $"{GetMemory().ToString()}");
            }

            public override void PerformMaintenance()
            {
                if (GetIsOn() == true && Memory < 30)
                {
                    Console.WriteLine($"\n{GetName()} - Czyszczenie pamięci\n");
                }

                if (GetIsOn() && GetMemory() < 30 && BatteryLevel < 50) 
                {
                    Console.WriteLine($"\n{GetName()} - Optymalizacja systemu\n");
                }
            }
            /////////////////////////
        }


        class Laptop : ElectronicDevice
        {
            int TemperatureCPU { get; set; }

            int BatteryLevel { get; set;  }

            public Laptop(string name, bool ison,string type, int temp, int bat) : base(name,ison,type)
            {
                TemperatureCPU = temp;
                BatteryLevel = bat;
            }

            ///////// Gettery //////////
            public int GetTempCpu()
            {
                return TemperatureCPU;
            }


            public int GetBatteryLevel()
            {
                return BatteryLevel;
            }

            //////////////////////////////


            ////////// OVERRIDE /////////
            public override void ShowStatus()
            {
                Console.WriteLine(
                    $"{GetName().PadRight(30)}" +
                    $"{(GetIsOn() ? "włączony".PadRight(20) : "wyłączony".PadRight(20))}" +
                    $"{GetTempCpu().ToString().PadRight(15)}" +
                    $"{GetBatteryLevel().ToString()}");
            }


            public override void PerformMaintenance()
            {
                if (GetIsOn() && GetTempCpu() > 80)
                {
                    Console.WriteLine($"\n{GetName()} - Czyszczenie wentylatorów.\n");
                }

                if (GetIsOn() && GetTempCpu() > 60 && GetBatteryLevel() < 30)
                {
                    Console.WriteLine($"\n{GetName()} - Aktualizacja sterowników.\n");
                }
            }
            //////////////////////////////

        }


        class Smartwatch : ElectronicDevice
        {
            int Steps { get; set; }

            int BatteryLevel { get; set; }


            public Smartwatch(string name, bool ison, string type, int steps, int battery) : base(name, ison, type)
            {
                Steps = steps;
                BatteryLevel= battery;
            }



            ///////// Gettery ////////
            public int GetSteps()
            {
                return Steps;
            }


            public int GetBattery()
            {
                return BatteryLevel;
            }

            /////////////////////////



            ////////// OVERRIDE /////////
            public override void ShowStatus()
            {
                Console.Write(
                    $"{GetName().ToString().PadRight(30)}" +
                    $"{(GetIsOn() ? "włączony".PadRight(20) : "wyłączony".PadRight(20))}" +
                    $"{GetSteps().ToString().PadRight(20)}" +
                    $"{GetBattery().ToString()}\n");                        
            }


            public override void PerformMaintenance()
            {
                if (GetIsOn() && GetSteps() > 500)
                {
                    Console.WriteLine($"\n{GetName()} - Reset czujników\n");
                }

                if (GetIsOn() && GetSteps() > 500 && GetBattery() < 30)
                {
                    Console.WriteLine($"\n{GetName()} - Synchronizacja danych\n");
                }
            }
            ////////////////////////////


        }


        class DeviceManager
        {
            List<ElectronicDevice> ElectronicDevices = new List<ElectronicDevice>();

           
            ////////// DODAWANIE URZĄDZENIA //////////
            public void AddDevice(ElectronicDevice eDevice)
            {
                ElectronicDevices.Add(eDevice);
            }

            //////// USUWANIE URZĄDZENIE ////////
            public void RemoveDeviceByName(string name)
            {
                var foundDevice = ElectronicDevices.FirstOrDefault(device => device.GetName() == name);

                if (foundDevice != null)
                {
                    ElectronicDevices.Remove(foundDevice);
                }
                else
                {
                    Console.WriteLine("Brak urządzenia w bazie.");
                }
            }


            ////////// ZNAJDOWANIE URZĄDZENIA /////////
            public void FindDeviceByName(string name)
            {
                var foundDevice = ElectronicDevices.FirstOrDefault(device => device.GetName() == name);

                if (foundDevice != null)
                {
                    Console.WriteLine("\nUrządzenie jest w bazie\n");

                    foundDevice.ShowStatus();
                }
                
                else Console.WriteLine("\nBrak urządzenia w bazie\n");
            }



            ////////// WŁĄCZENIE URZĄDZENIA //////////
            public void TurnOnDevice(string name)
            {
                bool wlaczony = false;

                var foundDevice = ElectronicDevices.FirstOrDefault(device => device.GetName() == name);

                if (foundDevice != null)
                {
                    foundDevice.TurnItOn();
                    wlaczony = true;
                } 
                else Console.WriteLine("\nBrak urządzenia w bazie\n");

                if (wlaczony) Console.WriteLine("\nWŁĄCZONO\n");
            }



            ////////// WYŁĄCZENIE URZĄDZENIA //////////
            public void TurnOffDevice(string name)
            {
                bool wylaczony = false;

                var foundDevice = ElectronicDevices.FirstOrDefault(device => device.GetName() == name);

                if (foundDevice != null)
                {
                    foundDevice.TurnItOff();
                    wylaczony = true;
                }
                else Console.WriteLine("\nBrak urządzenia w bazie\n");


                if (wylaczony) Console.WriteLine("\nWŁĄCZONO\n");
            }


            ////////////// DIAGNOSTYKA //////////////
            public void RunDiagnostics()
            {
                foreach (var device in ElectronicDevices)
                {
                    device.PerformMaintenance();
                }
                    
            }




            ////////// WSZYSTKIE URZĄDZENIA //////////
            public void ShowAllDevices()
            {
                Console.WriteLine("\n\t\t\t\t-- Smartphones --\n");
                Console.Write("\nUrządzenie".PadRight(31) + "stan".PadRight(20) + "bateria (%)".PadRight(20) + "pamięć RAM (w GB)\n");
                Console.WriteLine("----------------------------------------------------------------------------------------");
                foreach (var device in ElectronicDevices)
                {
                    if (device.GetType() == "smartphone")
                    {
                        device.ShowStatus();
                    }
                }

                Console.WriteLine("\n\n\t\t\t\t-- Laptops --\n");
                Console.Write("\nUrządzenie".PadRight(31) + "stan".PadRight(20) + "bateria (%)".PadRight(15) + "pamięć (w GB)\n");
                Console.WriteLine("----------------------------------------------------------------------------------------");
                foreach (var device in ElectronicDevices)
                {
                    if (device.GetType() == "laptop")
                    {
                        device.ShowStatus();
                    }
                }



                Console.WriteLine("\n\n\t\t\t\t-- Smartwatches --\n");
                Console.Write("\nUrządzenie".PadRight(31) + "stan".PadRight(20) + "kroki".PadRight(20) + "bateria (%)\n");
                Console.WriteLine("----------------------------------------------------------------------------------------");
                foreach (var device in ElectronicDevices)
                {
                    if (device.GetType() == "smartwatch")
                    {
                        device.ShowStatus();
                    }
                }
                Console.WriteLine("\n\n");
            }

        }




        static void Main(string[] args)
        {
            DeviceManager manager = new DeviceManager();


            //Załadowanie bazy urządzeń
            manager.AddDevice(new Smartphone("Samsung Galaxy S22", false, "smartphone", 50, 8));
            manager.AddDevice(new Smartphone("iPhone 14 Pro", false, "smartphone", 70, 12));
            manager.AddDevice(new Smartphone("Xiaomi Redmi Note 12", true, "smartphone", 15, 16));
            manager.AddDevice(new Smartphone("Google Pixel 7", false, "smartphone", 49, 8));
            manager.AddDevice(new Smartphone("OnePlus 10T", true, "smartphone", 77, 12));


            manager.AddDevice(new Laptop("Lenovo ThinkPad X1 Carbon", true, "laptop",98, 75));
            manager.AddDevice(new Laptop("Dell XPS 13", false, "laptop", 50, 66));
            manager.AddDevice(new Laptop("HP Spectre x360", true, "laptop", 38, 80));
            manager.AddDevice(new Laptop("Asus ROG Zephyrus G14", false, "laptop", 79, 18));
            manager.AddDevice(new Laptop("Apple MacBook Pro 14", false, "laptop", 95, 58));


            manager.AddDevice(new Smartwatch("Garmin Venu 2", true, "smartwatch",831, 40));
            manager.AddDevice(new Smartwatch("Apple Watch Series 8", false, "smartwatch", 1005, 68));
            manager.AddDevice(new Smartwatch("Samsung Galaxy Watch 6", false, "smartwatch", 2155, 55));
            manager.AddDevice(new Smartwatch("Huawei Watch GT 3", true, "smartwatch", 165, 10));
            manager.AddDevice(new Smartwatch("Amazfit GTR 4", true, "smartwatch", 900, 100));










            while (true)
            {
                Console.WriteLine("====================================");

                Console.WriteLine(
                    "\n1 - Pokaż wszystkie urządzenia" +
                    "\n2 - Dodaj urządzenie" +
                    "\n3 - Usuń urządzenie" +
                    "\n4 - Znajdź urządzenie" +
                    "\n5 - Włącz urządzenie" +
                    "\n6 - Wyłącz urządzenie" +
                    "\n7 - Diagnostyka urządzeń" +
                    "\nk - koniec\n"
                    );

                Console.WriteLine("====================================\n\n");


                Console.Write("Wybierz opcję (1 - 7, k) > ");

                string odp = Console.ReadLine();




                /////////// POKAZUJE WSZYSTKIE URZĄDZENIA ///////////

                if (odp == "1")
                { 
                    Console.WriteLine("\n\t\t\t\tLista urządzeń w bazie:\n\n");

                    manager.ShowAllDevices();

                    
                }


                /////////// DODAWANIE URZĄDZENIA ///////////

                if (odp == "2")
                {
                    Console.Write("\n\nKtóry typ urządzenie chcesz dodać?\nsf - smartfon\nl - laptop\nsw - smartwatch\n> ");
                    string urzadzenie = Console.ReadLine();

                    //Dodanie smartfona

                    if (urzadzenie == "sf")
                    {
                        Console.Write("\nPodaj nazwę smartfona: ");
                        string nazwaSF = Console.ReadLine();

                        Console.Write("\nPodaj poziom naładowania baterii (%), np. 25 > ");
                        int.TryParse(Console.ReadLine(), out int bateriaSF);

                        Console.Write("\nPodaj ile ma pamięci RAM w GB, np. 8 > ");
                        int.TryParse(Console.ReadLine(), out int pamiecRam);

                        Console.Write("\nCzy telefon jest włączony (t/n)? > ");
                        string wlaczony = Console.ReadLine();

                        if (wlaczony == "t")
                        {
                            manager.AddDevice(new Smartphone(nazwaSF, true, "smartphone",bateriaSF, pamiecRam));
                        }

                        if(wlaczony == "n")
                        {
                            manager.AddDevice(new Smartphone(nazwaSF, false, "smartphone",bateriaSF, pamiecRam));
                        }
                    }

                    //Dodanie laptopa

                    if (urzadzenie == "l")
                    {
                        Console.Write("\nPodaj nazwę laptopa > ");
                        string nazwaL = Console.ReadLine();

                        Console.Write("\nPodaj temperaturę CPU, np. 75 > ");
                        int.TryParse(Console.ReadLine(), out int temperatura);

                        Console.Write("\nPodaj poziom naładowania baterii (%), np. 25 > ");
                        int.TryParse(Console.ReadLine(), out int bateria);

                        Console.Write("\nCzy laptop jest włączony (t/n)? > ");
                        string wlaczony = Console.ReadLine();

                        if (wlaczony == "t")
                        {
                            manager.AddDevice(new Laptop(nazwaL,true, "laptop",temperatura, bateria));
                        }

                        if (wlaczony == "n")
                        {
                            manager.AddDevice(new Laptop(nazwaL, false, "laptop",temperatura, bateria));
                        }
                    }

                    //Dodanie smartwatcha

                    if (urzadzenie == "sw")
                    {
                        Console.Write("\nPodaj nazwę smartwatcha > ");
                        string nazwaSW = Console.ReadLine();

                        Console.Write("\nPodaj ile kroków przeszedłeś, np. 681 > ");
                        int.TryParse(Console.ReadLine(), out int kroki);

                        Console.Write("\nPoda stopień naładowania batterii (%), np. 55 > ");
                        int.TryParse(Console.ReadLine(), out int bateria);

                        Console.Write("\nCzy laptop jest włączony (t/n)? > ");
                        string wlaczony = Console.ReadLine();

                        if (wlaczony == "t")
                        {
                            manager.AddDevice(new Smartwatch(nazwaSW, true, "smartwatch",kroki, bateria));
                        }

                        if (wlaczony == "n")
                        {
                            manager.AddDevice(new Smartwatch(nazwaSW, false, "smartwatch",kroki, bateria));
                        }
                    }
                }

                /////////// USUNIĘCIE URZĄDZENIA PO NAZWIE ///////////
                if (odp == "3")
                {
                    Console.Write("\nPodaj nazwę urządzenia, które chcesz usunąć: ");
                    string urzadzenie = Console.ReadLine();
                    manager.RemoveDeviceByName(urzadzenie);
                }


                /////////// ZNAJDOWANIE URZĄDZENIA /////////
                if (odp == "4")
                {
                    Console.Write("\nPodaj nazwę urządzenia, które chcesz znaleźć > ");
                    string urzadzenie = Console.ReadLine();
                    manager.FindDeviceByName(urzadzenie);
                }



                /////////// WŁACZENIE URZĄDZENIA ///////////
                if (odp == "5")
                {
                    Console.Write("\nKtóre urządzenie chcesz włączyć? > ");
                    string urzadzenie = Console.ReadLine();
                    manager.TurnOnDevice(urzadzenie);
                }

                /////////// WYŁACZENIE URZĄDZENIA ///////////
                if (odp == "6")
                {
                    Console.Write("\nKtóre urządzenie chcesz wyłączyć > ");
                    string urzadzenie = Console.ReadLine();
                    manager.TurnOffDevice(urzadzenie);
                }


                /////////// DIAGNOSTYKA ////////////////
                if(odp == "7")
                {
                    Console.WriteLine("\n++++++ Diagnostyka urządzeń ++++++\n");
                    manager.RunDiagnostics();
                }


                /////////// KONIEC ///////////
                if (odp == "k")
                {
                    Console.WriteLine("Koniec. Naciśnij dowolny klawisz aby zakończyć");
                    Console.ReadKey();
                    break;
                }
            }

        }
    }
}
