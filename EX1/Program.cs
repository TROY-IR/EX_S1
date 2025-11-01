using System.Linq;


namespace Ex1
{
    class Program
    {
        static void Main(string[] args)

        {
            while (true)
            {

                bool b = true;


                Console.WriteLine("what is your request? 1.tashkhis zoj , 2.tashkhis fard , 3.tashkhis adad aval , 4.ayne e, 5.adad kamel");
                string? t = Console.ReadLine();

                Console.WriteLine("number1:");
                string? n = Console.ReadLine();

                Console.WriteLine("number2:");
                string? n1 = Console.ReadLine();


                while (b)
                {


                    if (n.All(char.IsDigit) && n1.All(char.IsDigit) && t.All(char.IsDigit) && Convert.ToInt32(t) < 6 && Convert.ToInt32(t) > 0)
                    {
                        b = false;
                    }

                    if (!t.All(char.IsDigit) || Convert.ToInt32(t) > 6 || Convert.ToInt32(t) <= 0)
                    {
                        Console.WriteLine("coskol dorost vared con . what is your request? :");
                        t = Console.ReadLine();
                    }

                    if (!n.All(char.IsDigit))
                    {

                        Console.WriteLine("coskol dorost vared con-1:");
                        n = Console.ReadLine();
                    }

                    if (!n1.All(char.IsDigit))
                    {
                        Console.WriteLine("coskol dorost vared con-2:");
                        n1 = Console.ReadLine();
                    }



                }

                int nn = Convert.ToInt32(n);
                int nn1 = Convert.ToInt32(n1);
                int t1 = Convert.ToInt32(t);

                if (nn > nn1)
                {
                    int y = nn1;
                    nn1 = nn;
                    nn = y;
                }

                switch (t1)
                {
                    case 1:

                        Servises.IsZoj(nn, nn1);
                        break;

                    case 2:

                        Servises.IsFard(nn, nn1);
                        break;

                    case 3:

                        Servises.IsAval(nn, nn1);
                        break;

                    case 4:

                        Servises.IsAyne(nn, nn1);
                        break;

                    case 5:

                        Servises.IsCamel(nn, nn1);
                        break;
                }
            }
        }
        public static int Prime(int l)
        {

            bool b = true;
            int k11 = l;

            if(l == 2) { return 0; }

            while (b)
            {

                --k11;


                if (k11 == 0)
                {
                    Console.WriteLine("g");
                }

                int v = l % k11;



                if (k11 == 1)
                {

                    return 0;

                }
                else if (v == 0)
                {

                    return 1; 
                }



            }

            return 0;
        }
    }

    class Servises
    {
        public static int IsZoj(int n, int n1)
        {


            for(int i = n; i < n1; i++)
            {
            ++n;
            int v = n % 2;


                if (v == 0)
                {
                    Console.WriteLine(n);

                }
            }


            return 0;
        }

        public static int IsFard(int n, int n1)
        {

            for (int i = n; i < n1; i++)
            {
            ++n;
                int v = n % 2;

                if (v == 1)
                {
                    Console.WriteLine(n);
                }
            }

            return 0;
        }

        public static int IsAval(int n, int n1)
        {


            for (int i = n; i < n1; i++)
            {

            ++n;
            bool b = true;
            int k1 = n;

                while (b)
                {


                    --k1;
                    int v = n % k1;

                    if (k1 == 1)
                    {
                        Console.WriteLine(n);
                        b = false;
                    }
                    else if (v == 0)
                    {

                        b = false;
                    }



                }
            }
                return 0;
        }

        public static int IsAyne(int n, int n1)
        {
                HashSet<string> s = new HashSet<string>();

            for (int i = n; i < n1; i++)
            {

                ++n;

               string i1 = Convert.ToString(n);
               
                s.Add(i1);


                int ii = i1.Length;
                int v;

                if ((v = ii % 2) == 0)
                {
                    for (int io = ii / 2; io > 0; io--)
                    {
                        int OO1 = ii - io + 1;


                        if (i1[io - 1] != i1[OO1 - 1])
                        {
                            s.Remove(i1);

                        }
                    }
                }
                else
                {
                        for (int io = (ii - 1) / 2; io > 0; io--)
                        {
                             int OO = ii - io + 1;

                            if (i1[io - 1] != i1[OO - 1])
                            {
                            s.Remove(i1);
                            }
                        }
                    
                }

              
            }

            foreach (string i in s)
            {
                Console.WriteLine(i);
            }

            s.Clear();
            return 0;
        }

        public static int IsCamel(int n,int n1)
        {
            for (int i = n; i < n1; i++)
            {


                int v = n % 2;

                if (v == 0)
                {
                    int d = 2;

                    for(int ip = 1;  ip < 10000; ++ip)
                    {



                        if (Program.Prime(d) == 0)
                        {

                            double ip1 = d;

                            double k = Math.Pow(2,(ip1 - 1.0)) * ((Math.Pow(2,ip1) - 1.0));

                            if (k == n)
                            {
                                Console.WriteLine("     "+n);
                            }
                            else if (k > n)
                            {
                                break;
                            }

                        }
                        ++d;
                    }
            }

                ++n;
            }
                return 0;
        }

    }
}