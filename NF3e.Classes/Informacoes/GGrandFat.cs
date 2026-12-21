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
using System.Xml.Serialization;
using NF3e.Classes.Flags;
using NF3e.Classes.Formatacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#299 - gGrandFat - Grupo de faturamento da grandeza por competência.</summary>
    [Serializable]
    public class GGrandFat
    {
        /// <summary>#300 - CompetFat - Ano e mês de referência do faturamento (AAAAMM)</summary>
        [XmlElement("CompetFat")]
        public string CompetFat { get; set; }

        /// <summary>#301 - vFat - Valor faturado (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal vFat { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFat"/>.</summary>
        [XmlElement("vFat")]
        public string ProxyvFat
        {
            get { return FormatacaoDecimal.Formatar(vFat, 2, 4, "vFat"); }
            set { vFat = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#302 - uMed - Unidade de medida</summary>
        [XmlElement("uMed")]
        public UnidadeMedidaNF3e uMed { get; set; }

        /// <summary>#303 - qtdDias - Quantidade de dias faturados (2 dígitos)</summary>
        [XmlElement("qtdDias")]
        public string qtdDias { get; set; }
    }
}
