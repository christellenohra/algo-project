namespace algo_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] liste1 = { 5, 2, 4, 6, 1, 3 };
            int[] liste2 = (int[]) liste1.Clone();
            // perormance d'insertion 
            DateTime startInsertion= DateTime.Now ;
            Tri_par_insertion(liste1);
            DateTime endInsertion= DateTime.Now ;
            Console.WriteLine("insertion sort result: ");
            for (int i=0; i<liste1.Length; i++)
            {
                Console.Write(liste1[i]+" ");
            }
            Console.WriteLine();
            TimeSpan insertionTime= endInsertion-startInsertion;
            Console.WriteLine("Insertion sort time: "+insertionTime.TotalMilliseconds +"ms") ;

            Console.WriteLine();
            // selection sort performance
            DateTime startSelection = DateTime.Now ;
            Tri_par_selection(liste2);
            DateTime endSelection = DateTime.Now ;
            Console.WriteLine("selection sort result: ");
            for (int i=0; i<liste2.Length; i++)
            {
                Console.Write(liste2[i]+" ");
            }
            Console.WriteLine(); 
           TimeSpan selectionTime= endSelection-startSelection;
            Console.WriteLine("SELEction sort time: " + selectionTime.TotalMilliseconds + "ms");
            Console.ReadKey();
        }
        static void Tri_par_insertion (int[] liste)
        {
           for (int i = 0; i < liste.Length; i++)
            {
                int cle = liste[i];
                int k = i - 1;
                while (k >= 0 && cle < liste[k])
                {
                    liste[k+1]=liste[k];
                    k--;

                }
                liste[k + 1] = cle;
            }

        }
        static void Tri_par_selection(int[] liste)
        {
            for (int i = 0;i < liste.Length;i++)
            {
                int i_mini = i;
                int mini = liste[i];
                for (int j =i+1; j < liste.Length; j++)
                {
                    if (liste[j] < mini)
                    {
                        i_mini = j;
                        mini= liste[j];
                    }
                }
                int t = liste[i];
                liste[i] = liste[i_mini];
                liste[i_mini] = t;
            }
  
        }
        
    }
}
