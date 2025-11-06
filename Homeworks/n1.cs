using System;

class Polynomial
{
    private int degree;
    private double[] coefs;

    public Polynomial()
    {
        degree = 0;
        coefs = new double[1] { 0.0 };
    }

    public Polynomial(double[] new_coeffs)
    {
        degree = new_coeffs.Length - 1;
        coefs = (double[])new_coeffs.Clone();
    }

    public int Degree
    {
        get { return degree; }
    }

    public double[] Coefs
    {
        get { return (double[])coefs.Clone(); }
    }

    public override string ToString()
    {
        string line = "";
        bool first = true;

        for (int i = 0; i < this.coefs.Length; i++)
        {
            if (coefs[i] == 0)
            {
                continue;
            }

            if (!first)
            {
                if (coefs[i] > 0)
                    line += " + ";
                else
                    line += " - ";
            }
            else
            {
                if (coefs[i] < 0)
                    line += "-";
                first = false;
            }

            double absCoeff = Math.Abs(coefs[i]);
            if (i == 0)
            {
                line += 1;
            }
            else if (i == 1)
            {
                if (absCoeff == 1)
                    line += "x";
                else
                    line += absCoeff + "x";
            }
            else
            {
                if (absCoeff == 1)
                    line += "x^" + i;
                else
                    line += absCoeff + "x^" + i;
            }
        }

        return line;
    }
}

class Program 
{
    static void Main(string[] args)
    {
        double[] coeffs = { 1.0, 0.0, 2.0 };
        Polynomial p = new Polynomial(coeffs); // 1 + 2x^2
        Console.WriteLine(p);
        
        double[] coeffs2 = { 0.0, 1.0, 0.0, 3.0 }; // x + 3x^3
        Polynomial p2 = new Polynomial(coeffs2);
        Console.WriteLine(p2);
        
        double[] coeffs3 = { 0.0, -2.0, 0.0, 1.0 }; // -2x + x^3
        Polynomial p3 = new Polynomial(coeffs3);
        Console.WriteLine(p3);
        
        double[] coeffs4 = { 0.0, 0.0, 0.0 }; // 0
        Polynomial p4 = new Polynomial(coeffs4);
        Console.WriteLine(p4);
        
        double[] coeffs5 = { 3.0, -1.0, 0.0, 2.0 }; // 3 - x + 2x^3
        Polynomial p5 = new Polynomial(coeffs5);
        Console.WriteLine(p5);
        
        double[] coeffs6 = { 1.0 }; 
        Polynomial p6 = new Polynomial(coeffs6);
        Console.WriteLine(p6);
    }
}