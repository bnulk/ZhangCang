using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumericalRecipes.LinearAlgebra
{
    public partial class Matrix
    {
        public static void Inverse_GaussJordan(ref Matrix a)
        {
            int n = a.row;
            if(n!=a.column)
            {
                throw new Exception("A不是方阵. ");
            }

            int[] s, js;
            int i, j, k;
            double d, p;
            s = new int[n];
            js = new int[n];
            for (k = 0; k <= n - 1; k++)
            {
                d = 0.0;
                for (i = k; i <= n - 1; i++)
                    for (j = k; j <= n - 1; j++)
                    {
                        p = Math.Abs(a[i, j]);
                        if (p > d) { d = p; s[k] = i; js[k] = j; }
                    }
                if (d + 1.0 == 1.0)
                {
                    throw new Exception("A为奇异矩阵！没有逆矩阵. ");
                }
                if (s[k] != k)
                    for (j = 0; j <= n - 1; j++)
                    {
                        p = a[k, j]; a[k, j] = a[s[k], j]; a[s[k], j] = p;
                    }
                if (js[k] != k)
                    for (i = 0; i <= n - 1; i++)
                    {
                        p = a[i, k]; a[i, k] = a[i, js[k]]; a[i, js[k]] = p;
                    }
                a[k, k] = 1.0 / a[k, k];
                for (j = 0; j <= n - 1; j++)
                    if (j != k) a[k, j] = a[k, j] * a[k, k];
                for (i = 0; i <= n - 1; i++)
                    if (i != k)
                        for (j = 0; j <= n - 1; j++)
                            if (j != k) a[i, j] = a[i, j] - a[i, k] * a[k, j];
                for (i = 0; i <= n - 1; i++)
                    if (i != k) a[i, k] = -a[i, k] * a[k, k];
            }
            for (k = n - 1; k >= 0; k--)
            {
                if (js[k] != k)
                    for (j = 0; j <= n - 1; j++)
                    {
                        p = a[k, j]; a[k, j] = a[js[k], j]; a[js[k], j] = p;
                    }
                if (s[k] != k)
                    for (i = 0; i <= n - 1; i++)
                    {
                        p = a[i, k]; a[i, k] = a[i, s[k]]; a[i, s[k]] = p;
                    }
            }
        }
    }
}
