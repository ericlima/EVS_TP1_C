using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVS_TP1_C
{
    class Operacoes
    {

        /// <summary>
        /// Retorna a média arredondada ou a soma dos elementos  do array valores, coansoante op
        /// </summary>
        /// <param name="op">m = média,s = soma</param>
        /// <param name="valores">Array com 4 ou menos elementos [-10,10]</param>
        /// <returns>média ou soma coansoante op</returns>
        public int CalculaArray(char op, int[] valores)
        {
            int res = 0;

            if (valores.Length < 4)
            {
                for (int i = 0; i < valores.Length; i++)
                {
                    if (valores[i] > 10 || valores[i] < -10)
                        return -1;
                    res += valores[i];
                }

                switch (op)
                {
                    case 'm':
                        return (int)Math.Round((res * 1.0) / valores.Length);

                    case 's':
                        return res;

                    default:
                        return -1;
                }
            }
            else
                return -1;
        }


        /// <summary>Classifica val de acordo com o parametro tipo
        /// </summary>
        /// <param name="tipo">Assume n ou e</param>
        /// <param name="input">Valor inteiro do intervalo [-10,10]</param>
        /// <returns>Designalção da classificação</returns>
        public String ClassificaEntrada(char tipo, int input)
        {

            switch (tipo)
            {
                case 'n':
                    if (input >= -10 && input < 0)
                        return "negativo";
                    else if (input > 0 && input <= 10)
                        return "positivo";
                    break;
                case 'e':
                    if (input >= -10 && input < -5)
                        return "negativo";
                    else if (input > -5 && input < 5)
                        return "neutro";
                    else
                        return "positivo";
                    default:
                        return "erro";
            }
            return "erro";
        }
    }
}
