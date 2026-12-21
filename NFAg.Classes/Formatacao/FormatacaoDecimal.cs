/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/
using System;
using System.Globalization;

namespace NFAg.Classes.Formatacao
{
    /// <summary>
    /// Formatação dos campos decimais da NFAg conforme os tipos do leiaute (ex.: <c>TDec_1302</c>,
    /// <c>TDec_1100_1104</c>, <c>TDec_0302a04</c>) do pacote de schemas PL_NFAg_NT2026.004 RTC_1.02.
    /// </summary>
    /// <remarks>
    /// A biblioteca atua como "carteiro": o valor informado é escrito no XML exatamente como recebido.
    /// Não há arredondamento nem cálculo. Quando o valor tem mais casas decimais do que o tipo do
    /// leiaute permite, é lançada uma <see cref="InvalidOperationException"/>, em vez de o valor ser
    /// alterado em silêncio.
    /// </remarks>
    public static class FormatacaoDecimal
    {
        /// <summary>
        /// Formata um valor decimal com, no mínimo, <paramref name="casasMinimas"/> e, no máximo,
        /// <paramref name="casasMaximas"/> casas decimais, usando ponto como separador (cultura invariante).
        /// </summary>
        /// <param name="valor">Valor a formatar.</param>
        /// <param name="casasMinimas">Quantidade mínima de casas decimais exigida pelo tipo do leiaute.</param>
        /// <param name="casasMaximas">Quantidade máxima de casas decimais admitida pelo tipo do leiaute.</param>
        /// <param name="campo">Nome da tag, usado na mensagem de erro.</param>
        /// <returns>O valor formatado para o XML.</returns>
        /// <exception cref="InvalidOperationException">Quando o valor tem mais casas decimais do que <paramref name="casasMaximas"/>.</exception>
        public static string Formatar(decimal valor, int casasMinimas, int casasMaximas, string campo)
        {
            if (casasMinimas < 0 || casasMaximas < casasMinimas)
                throw new ArgumentOutOfRangeException(nameof(casasMaximas), "Faixa de casas decimais inválida.");

            var casasInformadas = ContarCasasDecimais(valor);
            if (casasInformadas > casasMaximas)
                throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture,
                    "O campo {0} admite no máximo {1} casas decimais, mas o valor informado ({2}) tem {3}. A NFAg não arredonda valores: informe o valor já no formato do leiaute.",
                    campo, casasMaximas, valor.ToString(CultureInfo.InvariantCulture), casasInformadas));

            var formato = "0." + new string('0', casasMinimas) + new string('#', casasMaximas - casasMinimas);
            if (casasMaximas == 0)
                formato = "0";

            return valor.ToString(formato, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Formata um valor decimal opcional. Devolve <c>null</c> quando o valor não foi informado,
        /// o que faz o <see cref="System.Xml.Serialization.XmlSerializer"/> omitir a tag.
        /// </summary>
        /// <param name="valor">Valor a formatar.</param>
        /// <param name="casasMinimas">Quantidade mínima de casas decimais.</param>
        /// <param name="casasMaximas">Quantidade máxima de casas decimais.</param>
        /// <param name="campo">Nome da tag, usado na mensagem de erro.</param>
        /// <returns>O valor formatado, ou <c>null</c>.</returns>
        public static string Formatar(decimal? valor, int casasMinimas, int casasMaximas, string campo)
        {
            return valor.HasValue ? Formatar(valor.Value, casasMinimas, casasMaximas, campo) : null;
        }

        /// <summary>
        /// Converte o texto de uma tag decimal do XML (ponto como separador) em <see cref="decimal"/>.
        /// </summary>
        /// <param name="valor">Texto da tag.</param>
        /// <returns>O valor convertido.</returns>
        public static decimal Ler(string valor)
        {
            return decimal.Parse(valor, NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Converte o texto de uma tag decimal opcional. Texto nulo ou vazio resulta em <c>null</c>.
        /// </summary>
        /// <param name="valor">Texto da tag.</param>
        /// <returns>O valor convertido, ou <c>null</c>.</returns>
        public static decimal? LerOpcional(string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? (decimal?)null : Ler(valor);
        }

        /// <summary>
        /// Conta as casas decimais significativas do valor (zeros à direita não contam).
        /// </summary>
        /// <param name="valor">Valor a analisar.</param>
        /// <returns>Quantidade de casas decimais significativas.</returns>
        public static int ContarCasasDecimais(decimal valor)
        {
            var texto = valor.ToString(CultureInfo.InvariantCulture);
            var ponto = texto.IndexOf('.');
            if (ponto < 0)
                return 0;

            return texto.Substring(ponto + 1).TrimEnd('0').Length;
        }
    }
}
