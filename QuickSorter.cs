
namespace AlgoritmosOrdenamiento 
{
    public class QuickSorter 
    {
        public static void Ordenar(int[] arr, int inicio, int fin) 
        {
            if (inicio < fin) 
            {
                int pi = Particionar(arr, inicio, fin);
                Ordenar(arr, inicio, pi - 1);
                Ordenar(arr, pi + 1, fin);
            }
        }
        
        private static int Particionar(int[] arr, int inicio, int fin) 
        {
            int pivote = arr[fin];
            int i = (inicio - 1);
            
            for (int j = inicio; j < fin; j++) 
            {
                if (arr[j] <= pivote) 
                {
                    i++;
                    int temp1 = arr[i]; 
                    arr[i] = arr[j]; 
                    arr[j] = temp1;
                }
            }
            
            int temp2 = arr[i + 1]; 
            arr[i + 1] = arr[fin]; 
            arr[fin] = temp2;
            
            return i + 1;
        }
    }
}