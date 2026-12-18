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
    /// <summary>#98 - gSaldoCred - Grupo de saldo de créditos do SCEE.</summary>
    [Serializable]
    public class GSaldoCred
    {
        /// <summary>#99 - tpPosTar - Tipo de posto tarifário</summary>
        [XmlElement("tpPosTar")]
        public PostoTarifario tpPosTar { get; set; }

        /// <summary>#100 - vSaldAnt - Saldo anterior de créditos em kWh (TDec_1100_1104)</summary>
        [XmlIgnore]
        public decimal vSaldAnt { get; set; }

        /// <summary>Proxy de serialização de <see cref="vSaldAnt"/>.</summary>
        [XmlElement("vSaldAnt")]
        public string ProxyvSaldAnt
        {
            get { return FormatacaoDecimal.Formatar(vSaldAnt, 2, 4, "vSaldAnt"); }
            set { vSaldAnt = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#101 - vCredExpirado - Créditos expirados em kWh (TDec_1100_1104)</summary>
        [XmlIgnore]
        public decimal vCredExpirado { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCredExpirado"/>.</summary>
        [XmlElement("vCredExpirado")]
        public string ProxyvCredExpirado
        {
            get { return FormatacaoDecimal.Formatar(vCredExpirado, 2, 4, "vCredExpirado"); }
            set { vCredExpirado = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#102 - vSaldAtual - Saldo atual de créditos em kWh (TDec_1100_1104)</summary>
        [XmlIgnore]
        public decimal vSaldAtual { get; set; }

        /// <summary>Proxy de serialização de <see cref="vSaldAtual"/>.</summary>
        [XmlElement("vSaldAtual")]
        public string ProxyvSaldAtual
        {
            get { return FormatacaoDecimal.Formatar(vSaldAtual, 2, 4, "vSaldAtual"); }
            set { vSaldAtual = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#103 - vCredExpirar - Créditos a expirar no próximo ciclo em kWh (TDec_1100_1104; sequência opcional com CompetExpirar)</summary>
        [XmlIgnore]
        public decimal? vCredExpirar { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCredExpirar"/>.</summary>
        [XmlElement("vCredExpirar")]
        public string ProxyvCredExpirar
        {
            get { return FormatacaoDecimal.Formatar(vCredExpirar, 2, 4, "vCredExpirar"); }
            set { vCredExpirar = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#104 - CompetExpirar - Competência de expiração dos créditos (AAAAMM; sequência opcional com vCredExpirar)</summary>
        [XmlElement("CompetExpirar")]
        public string CompetExpirar { get; set; }
    }
}
