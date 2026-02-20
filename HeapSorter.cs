namespace AlgoritmosOrdenamiento 
{
    public class HeapSorter 
    {
        public static void Ordenar(int[] arr) 
        {
            int n = arr.Length;
            
            for (int i = n / 2 - 1; i >= 0; i--) 
                Heapify(arr, n, i);
                
            for (int i = n - 1; i > 0; i--) 
            {
                int temp = arr[0]; 
                arr[0] = arr[i]; 
                arr[i] = temp;
                Heapify(arr, i, 0);
            }
        }
        
        private static void Heapify(int[] arr, int n, int i) 
        {
            int mayor = i;
            int izquierda = 2 * i + 1;
            int derecha = 2 * i + 2;
            
            if (izquierda < n && arr[izquierda] > arr[mayor]) 
                mayor = izquierda;
                
            if (derecha < n && arr[derecha] > arr[mayor]) 
                mayor = derecha;
                
            if (mayor != i) 
            {
                int swap = arr[i]; 
                arr[i] = arr[mayor]; 
                arr[mayor] = swap;
                Heapify(arr, n, mayor);
            }
        }
    }
}