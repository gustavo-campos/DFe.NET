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
using System.Xml.Serialization;
using NF3e.Classes.Flags;
using NF3e.Classes.Formatacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#138 - gAdBand - Grupo de adicional de bandeira tarifária.</summary>
    [Serializable]
    public class GAdBand
    {
        /// <summary>#139 - dIniAdBand - Data de início da bandeira (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dIniAdBand { get; set; }

        /// <summary>Proxy de serialização de <see cref="dIniAdBand"/>.</summary>
        [XmlElement("dIniAdBand")]
        public string ProxydIniAdBand
        {
            get { return dIniAdBand.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dIniAdBand = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#140 - dFimAdBand - Data de fim da bandeira (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dFimAdBand { get; set; }

        /// <summary>Proxy de serialização de <see cref="dFimAdBand"/>.</summary>
        [XmlElement("dFimAdBand")]
        public string ProxydFimAdBand
        {
            get { return dFimAdBand.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dFimAdBand = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#141 - tpBand - Tipo da bandeira tarifária</summary>
        [XmlElement("tpBand")]
        public TipoBandeira tpBand { get; set; }

        /// <summary>#142 - vAdBand - Valor do adicional tarifário (TDec_1302_1310; bandeira verde: 0.00)</summary>
        [XmlIgnore]
        public decimal vAdBand { get; set; }

        /// <summary>Proxy de serialização de <see cref="vAdBand"/>.</summary>
        [XmlElement("vAdBand")]
        public string ProxyvAdBand
        {
            get { return FormatacaoDecimal.Formatar(vAdBand, 2, 10, "vAdBand"); }
            set { vAdBand = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#143 - vAdBandAplic - Valor do adicional tarifário aplicado (TDec_1302_1310; sequência opcional com motDifBand)</summary>
        [XmlIgnore]
        public decimal? vAdBandAplic { get; set; }

        /// <summary>Proxy de serialização de <see cref="vAdBandAplic"/>.</summary>
        [XmlElement("vAdBandAplic")]
        public string ProxyvAdBandAplic
        {
            get { return FormatacaoDecimal.Formatar(vAdBandAplic, 2, 10, "vAdBandAplic"); }
            set { vAdBandAplic = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#144 - motDifBand - Motivo da diferença do adicional (sequência opcional com vAdBandAplic)</summary>
        [XmlElement("motDifBand")]
        public MotivoDiferencaTarifa? motDifBand { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="motDifBand"/> deve ser serializado.</summary>
        public bool motDifBandSpecified { get { return motDifBand.HasValue; } }
    }
}
