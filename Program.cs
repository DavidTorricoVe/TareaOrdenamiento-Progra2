namespace AlgoritmosOrdenamiento 
{
    class Program 
    {
        static void Main(string[] args) 
        {
            // Este es el arreglo desordenado de prueba
            int[] arregloOriginal = { 34, 12, 54, 2, 3, 7, 1, 99, 23, 45 };
            
            Console.WriteLine("Original:   " + string.Join(", ", arregloOriginal));
            
            // Prueba de Shell Sort
            int[] arrShell = (int[])arregloOriginal.Clone();
            ShellSorter.Ordenar(arrShell);
            Console.WriteLine("Shell Sort: " + string.Join(", ", arrShell));

            // Prueba de Heap Sort
            int[] arrHeap = (int[])arregloOriginal.Clone();
            HeapSorter.Ordenar(arrHeap);
            Console.WriteLine("Heap Sort:  " + string.Join(", ", arrHeap));

            // Prueba de Quick Sort
            int[] arrQuick = (int[])arregloOriginal.Clone();
            QuickSorter.Ordenar(arrQuick, 0, arrQuick.Length - 1);
            Console.WriteLine("Quick Sort: " + string.Join(", ", arrQuick));
        }
    }
}