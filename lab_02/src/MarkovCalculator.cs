using System;
using System.Collections.Generic;
using System.Numerics;

namespace lab_02
{
    public class MarkovCalculator
    {
        private const double TIME_DELTA = 0.001;
        private const double EPS = 0.00001;

        private static double FindLambda2(double[,] matrix, int size)
        {
            // Создаем матрицу для MathNet
            var mat = MathNet.Numerics.LinearAlgebra.Matrix<double>.Build.Dense(size, size);
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    mat[i, j] = matrix[i, j];

            // Находим собственные значения
            var eigen = mat.Evd();
            var eigenvalues = eigen.EigenValues;

            // Ищем λ₂ - наибольшее по модулю отрицательное (кроме нуля)
            double lambda2 = double.NegativeInfinity;

            foreach (var eigenValue in eigenvalues)
            {
                double realPart = eigenValue.Real;

                // Пропускаем близкие к нулю и положительные
                if (Math.Abs(realPart) < 1e-10 || realPart > 0) continue;

                if (Math.Abs(realPart) > Math.Abs(lambda2))
                {
                    lambda2 = realPart;
                }
            }

            // Если не нашли отрицательных, используем наименьшее по модулю ненулевое
            if (lambda2 == double.NegativeInfinity)
            {
                foreach (var eigenValue in eigenvalues)
                {
                    double realPart = eigenValue.Real;
                    if (Math.Abs(realPart) > 1e-10 && Math.Abs(realPart) < Math.Abs(lambda2))
                    {
                        lambda2 = realPart;
                    }
                }
            }

            return lambda2;
        }

        private static double[] CalculateCi2(double[,] matrix, double lambda2, int size, List<double> probs)
        {
            // Находим собственный вектор для λ₂
            double[] v2 = FindEigenvector(matrix, lambda2, size);

            // Начальное распределение
            double[] p0 = new double[size];
            for (int i = 0; i < size; i++) p0[i] = 1.0 / size;

            // Вычисляем коэффициенты c_i2 = (P(0)_i - π_i) / v2_i
            double[] ci2 = new double[size];
            for (int i = 0; i < size; i++)
            {
                ci2[i] = (p0[i] - probs[i]) / v2[i];
            }

            return ci2;
        }

        private static Complex[] GetEigenvalues(double[,] matrix, int size)
        {
            // Используем библиотеку MathNet.Numerics для нахождения собственных значений
            var mat = MathNet.Numerics.LinearAlgebra.Matrix<double>.Build.Dense(size, size);
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    mat[i, j] = matrix[i, j];

            var eigen = mat.Evd();
            return eigen.EigenValues.ToArray();
        }

        private static double[] FindEigenvector(double[,] matrix, double eigenvalue, int size)
        {
            // Решаем (A - λI)v = 0 для нахождения собственного вектора
            // Упрощенная реализация - на практике лучше использовать MathNet.Numerics
            double[,] A_minus_lambdaI = new double[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    A_minus_lambdaI[i, j] = matrix[i, j] - ((i == j) ? eigenvalue : 0);
                }
            }

            // Для простоты возвращаем приближенный вектор
            // В реальной реализации нужно решить систему
            double[] eigenvector = new double[size];
            for (int i = 0; i < size; i++) eigenvector[i] = 1.0;
            return eigenvector;
        }

        public static bool IsStronglyConnected(double[,] matrix, int size)
        {
            List<int>[] adj = new List<int>[size];
            for (int i = 0; i < size; i++) adj[i] = new List<int>();

            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    if (i != j && matrix[i, j] > 0) adj[i].Add(j);

            for (int start = 0; start < size; start++)
            {
                bool[] visited = new bool[size];
                Queue<int> queue = new Queue<int>();
                queue.Enqueue(start);
                visited[start] = true;
                int count = 1;

                while (queue.Count > 0)
                {
                    int u = queue.Dequeue();
                    foreach (int v in adj[u])
                    {
                        if (!visited[v])
                        {
                            visited[v] = true;
                            queue.Enqueue(v);
                            count++;
                        }
                    }
                }
                if (count != size) return false;
            }
            return true;
        }

        private static double[,] GetCoefMatrix(double[,] matrix, int size)
        {
            double[,] coef = new double[size, size];
            for (int i = 0; i < size; i++)
            {
                double sumRow = 0;
                for (int k = 0; k < size; k++) sumRow += matrix[i, k];

                for (int j = 0; j < size; j++)
                    coef[i, j] = (i == j) ? -sumRow + matrix[i, j] : matrix[j, i];
            }
            return coef;
        }

        public static List<double> CalculateProbabilities(double[,] matrix, int size)
        {
            double[,] coef = GetCoefMatrix(matrix, size);
            for (int j = 0; j < size; j++) coef[size - 1, j] = 1;

            double[] b = new double[size];
            b[size - 1] = 1;

            double[] x = GaussianElimination(coef, b, size);
            return new List<double>(x);
        }

        private static List<double> CalculateDelta(double[,] matrix, List<double> probCurr, int size)
        {
            double[,] coef = GetCoefMatrix(matrix, size);
            List<double> delta = new List<double>();
            for (int i = 0; i < size; i++)
            {
                double sum = 0;
                for (int j = 0; j < size; j++) sum += coef[i, j] * probCurr[j];
                delta.Add(sum * TIME_DELTA);
            }
            return delta;
        }

        //public static List<double> CalculateTimes(double[,] matrix, List<double> probs, int size)
        //{
        //    // Упрощенная формула: T = ln(1/ε) / |λ₂|
        //    double lambda2 = FindLambda2(matrix, size);

        //    if (Math.Abs(lambda2) < 1e-10)
        //        throw new Exception("Не удалось найти λ₂");

        //    double T = Math.Log(1.0 / EPS) / Math.Abs(lambda2);

        //    // Для всех состояний время одинаковое (максимальное)
        //    List<double> times = new List<double>();
        //    for (int i = 0; i < size; i++)
        //    {
        //        times.Add(T);
        //    }

        //    return times;
        //}
        //public static List<double> CalculateTimes(double[,] matrix, List<double> probs, int size)
        //{
        //    double timeCurr = 0.0;
        //    List<double> probCurr = new List<double>();
        //    for (int i = 0; i < size; i++) probCurr.Add(1.0 / size);
        //    //probCurr.Add(1.0);
        //    //for (int i = 0; i < size - 1; i++)
        //    //    probCurr.Add(0.0);

        //    List<double> times = new List<double>();
        //    for (int i = 0; i < size; i++) times.Add(0.0);

        //    while (times.Exists(t => t == 0.0))
        //    {
        //        //foreach (var el in probCurr)
        //        //    Console.Write($"{el} ");
        //        //Console.WriteLine();
        //        List<double> delta = CalculateDelta(matrix, probCurr, size);
        //        for (int i = 0; i < size; i++)
        //        {
        //            if (times[i] == 0.0 && Math.Abs(probCurr[i] - probs[i]) <= EPS)
        //                times[i] = timeCurr;
        //            probCurr[i] += delta[i];
        //        }
        //        timeCurr += TIME_DELTA;
        //    }
        //    return times;
        //}
        public static List<double> CalculateTimes(double[,] matrix, List<double> probs, int size)
        {
            List<double> times = new List<double>();

            // Для каждого состояния вычисляем T_i = 1 / sum(λ_ij)
            for (int i = 0; i < size; i++)
            {
                double sum = 0;
                for (int j = 0; j < size; j++)
                {
                    if (i != j)
                        sum += matrix[i, j];
                }

                double Ti = probs[i] / sum; // если sum=0, берем большое время
                times.Add(Ti);
            }

            return times;
        }

        private static double[] GaussianElimination(double[,] A, double[] b, int n)
        {
            double[,] aug = new double[n, n + 1];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) aug[i, j] = A[i, j];
                aug[i, n] = b[i];
            }

            for (int p = 0; p < n; p++)
            {
                int max = p;
                for (int i = p + 1; i < n; i++)
                    if (Math.Abs(aug[i, p]) > Math.Abs(aug[max, p])) max = i;

                for (int j = 0; j <= n; j++)
                {
                    double tempVal = aug[p, j];
                    aug[p, j] = aug[max, j];
                    aug[max, j] = tempVal;
                }

                if (Math.Abs(aug[p, p]) < 1e-10) throw new Exception("Матрица вырождена");

                for (int i = p + 1; i < n; i++)
                {
                    double alpha = aug[i, p] / aug[p, p];
                    for (int j = p; j <= n; j++) aug[i, j] -= alpha * aug[p, j];
                }
            }

            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++) sum += aug[i, j] * x[j];
                x[i] = (aug[i, n] - sum) / aug[i, i];
            }
            return x;
        }
    }
}