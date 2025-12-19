namespace algo_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] liste = { 5, 2, 4, 6, 1, 3 };
            Tri_par_insertion(liste); 
            for (int i = 0; i < liste.Length; i++)
            {
                Console.Write(liste[i]+" ");
            }
            Console.WriteLine();
            Tri_par_selection(liste);
            for(int i = 0;i < liste.Length;i++)
            {
                Console.Write(liste[i] + " ");
            }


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
                for (int j = 0; j < liste.Length; j++)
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
