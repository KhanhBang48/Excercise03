namespace Excercise03
{
    internal class Excercise03
    {
        public static void Main(string[] args) 
        {
            Ex1();
            Ex2();
            Ex3();
            Ex4();
            Ex5();
            Ex6();
            Ex7();
            Ex8();
            Ex9();
            Ex10();
            Game_engine();
            Game_Taixiu();
        }
        // Check whether a given number is even or odd.
        static void Ex1()
        {
            Console.Write("Moi nhap 1 so: ");
            int so = Convert.ToInt32(Console.ReadLine());
            if (so % 2 == 0)
                Console.WriteLine($"So {so} la: So chan");
            else
                Console.WriteLine($"So {so} la: So le");
        }
        // Find the largest of three numbers.
        static void Ex2()
        {
            Console.WriteLine(" Nhap ba so ngau nhien");
            Console.Write(" Moi nhap so dau tien: ");
            double so1 = Convert.ToDouble(Console.ReadLine());
            Console.Write(" Moi nhap so thu hai; ");
            double so2 = Convert.ToDouble(Console.ReadLine());
            Console.Write(" Moi nhap so thu ba: ");
            double so3 = Convert.ToDouble(Console.ReadLine());
            if ((so1 >= so2) && (so1 >= so3))
                Console.WriteLine($"The largest number: {so1}");
            else if ((so2 >= so1) && (so2 >= so3))
                Console.WriteLine($"The largest number: {so2}");
            else
                Console.WriteLine($"The largest number: {so3}");
        }
        // Accept a coordinate point in an XY coordinate system and determine in which quadrant the coordinate point lies.
        static void Ex3()
        {
            Console.WriteLine("Nhap toa do");
            Console.Write("Nhap toa do x: ");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap toa do y: ");
            double y = Convert.ToDouble(Console.ReadLine());
            if ((x > 0) && (y > 0))
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the First quadrant");
            else if ((x < 0) && (y > 0))
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the Second quadrant");
            else if ((x < 0) && (y < 0))
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the Third quadrant");
            else if ((x > 0) && (y > 0))
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the Fourth quadrant");
            else
                Console.WriteLine($"The coordinate point ({x},{y}) lies in the origin");
        }
        // Check whether a triangle is Equilateral, Isosceles or Scalene.
        static void Ex4()
        {
            Console.WriteLine("Nhap cac canh tam giac");
            Console.Write("Nhap canh 1: ");
            double c1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap canh 2: ");
            double c2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhap canh 3: ");
            double c3 = Convert.ToDouble(Console.ReadLine());
            if (c1 == c2 && c1 == c3)
                Console.WriteLine("=> Tam giac deu");
            else if (c1 == c2 || c1 == c3 || c2 == c3)
                Console.WriteLine("=> Tam giac can");
            else Console.WriteLine("=> Tam giac thuong");
        }
        // Read 10 numbers and find their average and sum.
        static void Ex5()
        {
            double sum = 0;
            double avg = 0;
            for (int i = 0; i <= 10; i++)
            {
                Console.Write($"Moi nhap so {i}: ");
                double x = Convert.ToDouble(Console.ReadLine());
                sum += x;
            }
            avg = sum / 10;
            Console.WriteLine($"=> Sum = {sum}");
            Console.WriteLine($"=> Average = {avg}");
        }
        // Display the multiplication table of a given integer.
        static void Ex6()
        {
            for (int i = 2; i <= 10; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    Console.WriteLine($"{i} x {j} = {i * j}");
                }
                Console.WriteLine("------*------");
            }
        }
        // Display a pattern like triangles with a number.
        static void Ex7()
        {
            Console.WriteLine(@" 
1
12
123
1234");
            Console.WriteLine(@"
1
2 3
4 5 6
7 8 9 10");
            Console.WriteLine(@"
    1
   2 3
  4 5 6
7 8 9 10");
        }
        // Display the n terms of harmonic series and their sum. 1 + 1/2 + 1/3 + 1/4 + 1/5 ... 1/n terms
        static void Ex8()
        {
            Console.WriteLine("Moi nhap mau so n: ");
            int n = Convert.ToInt32(Console.ReadLine());
            double sum = 0;
            Console.Write("Harmonic series:"); 
            for (int i = 1; i <= n; i++) 
            {
                if (i == 1)
                    Console.Write("1");
                else
                    Console.Write($"+ 1/{i}");
            sum += 1 / i;
            }
            Console.WriteLine($" = {sum}:");
            Console.ReadKey();
        }
        // Write a program to find the ‘perfect’ numbers within a given number range.
        static void Ex9()
        {
            Console.WriteLine("Enter a number range.");
            Console.Write("Start number:");
            int m = Convert.ToInt32(Console.ReadLine());
            Console.Write("End number:");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.Write($"Perfect numbers between {m} to {n} are: ");
            bool firstNumber = true;
            for (int i = m; i <= n; i++)
            {
                int sum = 0;
                for (int j = 1; j < i; j++)
                {
                    if (i % j == 0)
                        sum += j;
                }
                if (sum == i)
                    if (firstNumber)
                    {
                        Console.Write(i);
                        firstNumber = false;
                    }
                else
                     Console.Write($", {i}");
            }
        }
        // Write a program to determine whether a given number is prime or not.
        static void Ex10()
        {
            Console.Write("Enter a number:");
            int num = Convert.ToInt32(Console.ReadLine());
            bool isPrime = true;

            if (num <= 1)
            {
                isPrime = false;
            }
            else if (num == 2)
            {
                isPrime = true;
            }
            else if (num % 2 == 0)
            {
                isPrime = false;
            }
            else
            {
                for (int i = 3; i * i <= num; i += 2)
                {
                    if (num % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
            }
            if (isPrime)
                Console.WriteLine(num + " is a prime number.");
            else
                Console.WriteLine(num + " is not a prime number.");
        }
        static void Game_engine()
        // Game_engine
        /*
         * Yêu cầu thêm: Cho 100$ là tiền quỹ, mỗi ván chơi thắng/thua thì được/mất 4/7/1010$ theo level.
         * Chơi cho đến khi không chơi nữa hoặc hết tiền.
         * Thống kê số ván thắng/thua, số tiền có trong quỹ.
         */
        {
            Console.WriteLine("\nChao mung den voi tro choi Doan so\n");
            Console.WriteLine("Phan thuong thang/thua cho moi vong:\n\tKho: 4$\n\tTrung binh:7$\n\tDe: 10$");
            Console.WriteLine("Level:\n\tKho: 4 lan choi\n\tTrung binh: 7 lan choi\n\tDe: 10 lan choi"); 
            int money = 100; // vốn ban đầu
            int winCount = 0; // đếm số lần thắng
            int loseCount = 0; // đếm số lần thua
            do
            {
                Console.Write("Ban chon cap do nao? [1 - Kho ; 2 - Trung binh ; 3 - De]:");
                int level;
                while (!int.TryParse(Console.ReadLine(), out level) || level < 1 || level > 3)
                {
                    Console.Write("Vui long nhap so hop le.\nBan chon cap do nao? [1 - Kho ; 2 - Trung binh ; 3 - De]:");
                }
                int solanchoi = level == 1 ? 4 : (level == 2 ? 7 :10);
                int thuong = level == 1 ? 4 : (level == 2 ? 7 : 10);

                Random rnd = new Random();
                int comp_num = rnd.Next(0, 100) + 1;

                bool is_won = false;
                for (int i = 0; i < solanchoi; i++)
                {
                    Console.Write($"Lan {i + 1}. Ban doan so may [1-100]: ");
                    int man_num;
                    while (!int.TryParse(Console.ReadLine(), out man_num) || man_num < 1 || man_num > 100)
                    {
                        Console.Write("Vui long nhap so hop le.\nBan doan so may [1-100]: ");
                    }
                    if (man_num == comp_num)
                    {
                        is_won = true;
                        Console.WriteLine("You are Genius!.");
                        break;
                    }
                    else
                    {
                        if (man_num > comp_num)
                        {
                            Console.WriteLine("So ban doan lon hon so may nghi.");
                        }
                        else
                        {
                            Console.WriteLine("So ban doan nho hon so may nghi.");
                        }
                    }
                }
                if (!is_won)
                {
                    Console.WriteLine($"May nghi ra so {comp_num}.");
                }
                if (!is_won)
                {
                    money -= thuong;
                    loseCount++;
                    Console.WriteLine($"Ban mat {thuong}$\nTong tien: {money}$.");
                }
                else
                {
                    money += thuong;
                    winCount++;
                    Console.WriteLine($"Ban duoc {thuong}$\nTong tien: {money}$.");
                }
                if (money <= 0)
                {
                    Console.WriteLine("Het tien roi!");
                    break;
                }
                else
                {
                    Console.WriteLine("\nDam choi nua khong? <c/k>");
                    string tl = Console.ReadLine();
                    if (tl.ToLower().Equals("k"))
                    {
                        Console.WriteLine("Bye. Hen gap lai");
                        break;
                    }
                }
            } 
            while (true);
        }
        static void Game_Taixiu()
        {
            int money = 100;
            int winCount = 0;
            int loseCount = 0;
            int reward = 5;
            Console.WriteLine("Chao mung den voi tro choi Tai Xiu");
            Console.WriteLine("If you win/lose, recieve/lose 5$, if guess 5 and correct/wrong, recieve/lose 15$/5$.");
            do
            {
                //computer throw the dices from 1-6
                Random rnd = new Random();//thuật toán lấy số ngẫu nhiên
                int dice_1 = rnd.Next(1, 7);
                int dice_2 = rnd.Next(1, 7);
                int dice = dice_1 + dice_2;
                string result;
                if (dice > 5)
                {
                    result = "t";
                }
                else if (dice < 5)
                {
                    result = "x";
                }
                else
                {
                    result = "5";
                }

                //biến lưu trữ thắng thua
                bool is_won = false;

                //yêu cầu người dùng đoán tài/xỉu/5
                string guess;
                while (true)
                {
                    Console.Write("\nBan doan tai/xiu/5 <t/x/5>: ");
                    guess = Console.ReadLine().ToLower();

                    if (guess == "t" || guess == "x" || guess == "5")
                    {
                        break; // nhập hợp lệ thì thoát vòng lặp
                    }
                    else
                    {
                        Console.WriteLine("Cu phap khong hop le! Vui long chi nhap <t/x/5>.");
                    }
                }
                //so sánh với kết quả máy
                if (guess == result & guess == "t" || guess == result & guess == "x")
                {
                    money += reward;
                    winCount++;
                    Console.WriteLine($"\nBravo!!!.\nBan da thang them {reward}$, tong tien: {money}$.\n");
                }
                else if (guess == result & guess == "5")
                {
                    money += 3 * reward;
                    winCount++;
                    Console.WriteLine($"\nBravo!!!.\nBan da thang them {3 * reward}$, tong tien: {money}$.\n");
                }
                else
                {
                    money -= reward;
                    loseCount++;
                    Console.WriteLine($"\nOops!!!.\nBan da thua {reward}$, tong tien: {money}$.\n");
                }
                if (money <= 0)
                {
                    Console.WriteLine("\n\tBan da het tien. Tro choi ket thuc.");
                    break;
                }
                else
                {
                    //hỏi người chơi có chơi tiếp ko
                    Console.WriteLine("Ban co choi tiep ko: co/khong <c/k>");
                    string ans = Console.ReadLine();
                    if (ans.ToLower().Equals('k'))
                    {
                        Console.WriteLine("Bye! Hen gap lai");
                        break;//thoát vòng lặp do...while
                    }
                }
            }
            while (true);
        }
    }
}