using System.Numerics;
using System.Diagnostics;

namespace Aoc.Day04;

public partial class Day04
{
    static Complex exponent = new Complex(0, -2 * Math.PI);
    Complex[] twiddles = Enumerable.Range(0, 1 << 15).Select(i =>
    {
        return Complex.Exp(exponent * ((double)i / (1 << 16)));
    }).ToArray();


    Complex[] fft(Complex[] sequence)
    {
        var n = sequence.Length;
        if (!BitOperations.IsPow2(n))
            throw new ArgumentException("Sequence length must be a power of 2.");

        var res = (Complex[])sequence.Clone();
        bit_reverse_permute(res);

        for (var len = 2; len <= n; len *= 2)
        {
            var twiddle_step = (1 << 16) / len;
            for (var start = 0; start < n; start += len)
            {
                for (var i = 0; i < len / 2; i++)
                {
                    var root_of_unity = twiddles[i * twiddle_step];
                    var a = res[start + i];
                    var q = root_of_unity * res[start + i + len / 2];
                    res[start + i] = a + q;
                    res[start + i + len / 2] = a - q;
                }
            }
        }
        return res;
    }

    // Moves element i to the index whose binary digits are i's reversed (e.g. 001 <-> 100 for n = 8).
    void bit_reverse_permute(Complex[] values) {
        var n = values.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            var bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1)
                j ^= bit;
            j ^= bit;
            if (i < j)
                (values[i], values[j]) = (values[j], values[i]);
        }
    }

    public Complex[] inverse_fft(Complex[] freq)
    {
        var n = freq.Length;
        if (!BitOperations.IsPow2(n))
            throw new ArgumentException("Sequence length must be a power of 2.");

        var res = (Complex[])freq.Clone();

        for (var len = n; len >= 2; len /= 2)
        {
            var twiddle_step = (1 << 16) / len;
            for (var start = 0; start < n; start += len)
            {
                for (var i = 0; i < len / 2; i++)
                {
                    var root_of_unity = twiddles[i * twiddle_step];
                    var sum = res[start + i];
                    var diff = res[start + i + len / 2];
                    res[start + i] = (sum + diff) / 2;
                    res[start + i + len / 2] = (sum - diff) * 0.5 * Complex.Conjugate(root_of_unity);
                }
            }
        }

        bit_reverse_permute(res);
        return res;
    }

    Complex[] self_correlation_freq(int[] coeff, int size) {
        var padded = new Complex[size];
        for (var i = 0; i < coeff.Length; i++)
            padded[i] = coeff[i];

        var freq = fft(padded);
        for (var i = 0; i < size; i++)
            freq[i] *= Complex.Conjugate(freq[i]);
        return freq;
    }

    int[] multiply_integer_polynomials(int[] f_coeff, int[] g_coeff)
    {
        var f = integer_poly_to_complex(f_coeff);
        var g = integer_poly_to_complex(g_coeff);

        Complex[] fg = multiply_polynomials(f, g);
        int[] fg_ints = new int[fg.Length];
        for (var i = 0; i < fg.Length; i++)
        {
            Debug.Assert(Math.Abs(fg[i].Imaginary) < 0.000001);
            fg_ints[i] = (int)Math.Round(fg[i].Real);
        }
        return fg_ints;
    }

    int[] subtract_polynomials(int[] f_coeff, int[] g_coeff) {
        var n = Math.Max(f_coeff.Length, g_coeff.Length);
        var res = new int[n];
        for (var i = 0; i < n; i++)
        {
            res[i] = (f_coeff.Length <= i ? 0 : f_coeff[i]) - (g_coeff.Length <= i ? 0 : g_coeff[i]);
        }
        return res;
    }

    Complex[] integer_poly_to_complex(int[] coeff) {
        int n = coeff.Length;
        Complex[] complex_coeff = new Complex[n];

        for (var i = 0; i < n; i++)
            complex_coeff[i] = new Complex(coeff[i], 0.0);

        return complex_coeff;
    }

    int[] complex_poly_to_integer(Complex[] coeff) {
        int[] fg_ints = new int[coeff.Length];
        for (var i = 0; i < coeff.Length; i++)
        {
            Debug.Assert(Math.Abs(coeff[i].Imaginary) < 0.000001);
            fg_ints[i] = (int)Math.Round(coeff[i].Real);
        }
        return fg_ints;
    }

    // Where coefficients are given constant first
    Complex[] multiply_polynomials(Complex[] f_coeff, Complex[] g_coeff)
    {
        int deg_f = f_coeff.Length - 1;
        int deg_g = g_coeff.Length - 1;

        if (deg_f < 0 || deg_g < 0) return []; //0 times anything is 0
        uint d = BitOperations.RoundUpToPowerOf2((uint)deg_f + (uint)deg_g + 1);

        Complex[] f = new Complex[d];
        f_coeff.CopyTo(f);
        Complex[] g = new Complex[d];
        g_coeff.CopyTo(g);

        var eval_f = fft(f);
        var eval_g = fft(g);

        var eval_fg = eval_f.Zip(eval_g).Select(p => p.First * p.Second).ToArray();

        return inverse_fft(eval_fg);
    }
}
