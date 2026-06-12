namespace _612_2
{

 
        internal class Program
        {

            static void Main(string[] args)
            {
                int num = 3;
                Student s1 = new Student(num);
                s1[0] = "許光漢";
                s1[1] = "彭于晏";
                s1[2] = "DDD";
                for (int i = 0; i < num; i++)
                {
                    Console.WriteLine(s1[i]);
                }
            }
        }

    }