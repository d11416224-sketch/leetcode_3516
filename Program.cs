namespace leetcode_3516
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter x");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter y");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter z");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine("The Answer:");
            Console.WriteLine(findClosest(a,b,c));

             //回傳直int 1 or 2 or0 gj 輸入 x y z
            int findClosest(int x, int y, int z)
        　　{
            　//1. 輸入
            　//先算 x與y 到z的距離
            　int dx = x - z;
           　 int dy = y - z;

            　//2. 處理
            　if (dx < 0) dx = -dx;
            　if (dy < 0) dy = -dy;

            　//3.輸出
            　if (dx < dy)
            　{
            　    return 1;
            　}
            　else if (dx > dy)
           　 {
            　    return 2;
            　}
            　else
           　 {
            　    return 0;
                }
        　　}
        }
    }
}
