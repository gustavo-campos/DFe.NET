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
    /// <summary>#126 - gTarif - Grupo de tarifas por período.</summary>
    [Serializable]
    public class GTarif
    {
        /// <summary>#127 - dIniTarif - Data de início de vigência da tarifa (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dIniTarif { get; set; }

        /// <summary>Proxy de serialização de <see cref="dIniTarif"/>.</summary>
        [XmlElement("dIniTarif")]
        public string ProxydIniTarif
        {
            get { return dIniTarif.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dIniTarif = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#128 - dFimTarif - Data de fim de vigência da tarifa (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dFimTarif { get; set; }

        /// <summary>Proxy de serialização de <see cref="dFimTarif"/>.</summary>
        [XmlElement("dFimTarif")]
        public string ProxydFimTarif
        {
            get { return dFimTarif.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dFimTarif = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#129 - tpAto - Tipo de ato da ANEEL</summary>
        [XmlElement("tpAto")]
        public TipoAtoANEEL tpAto { get; set; }

        /// <summary>#130 - nAto - Número do ato da ANEEL (4)</summary>
        [XmlElement("nAto")]
        public string nAto { get; set; }

        /// <summary>#131 - anoAto - Ano do ato da ANEEL (AAAA)</summary>
        [XmlElement("anoAto")]
        public string anoAto { get; set; }

        /// <summary>#132 - tpTarif - Tipo de tarifa: 1 - TE; 2 - TUSD</summary>
        [XmlElement("tpTarif")]
        public TipoTarifa tpTarif { get; set; }

        /// <summary>#133 - cPosTarif - Código do posto tarifário</summary>
        [XmlElement("cPosTarif")]
        public PostoTarifarioCompleto cPosTarif { get; set; }

        /// <summary>#134 - uMed - Unidade de medida da tarifa</summary>
        [XmlElement("uMed")]
        public UnidadeMedidaTarifa uMed { get; set; }

        /// <summary>#135 - vTarifHom - Valor da tarifa homologada (TDec_0908)</summary>
        [XmlIgnore]
        public decimal vTarifHom { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTarifHom"/>.</summary>
        [XmlElement("vTarifHom")]
        public string ProxyvTarifHom
        {
            get { return FormatacaoDecimal.Formatar(vTarifHom, 8, 8, "vTarifHom"); }
            set { vTarifHom = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#136 - vTarifAplic - Valor da tarifa aplicada (TDec_0908; sequência opcional com motDifTarif)</summary>
        [XmlIgnore]
        public decimal? vTarifAplic { get; set; }

        /// <summary>Proxy de serialização de <see cref="vTarifAplic"/>.</summary>
        [XmlElement("vTarifAplic")]
        public string ProxyvTarifAplic
        {
            get { return FormatacaoDecimal.Formatar(vTarifAplic, 8, 8, "vTarifAplic"); }
            set { vTarifAplic = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#137 - motDifTarif - Motivo da diferença de tarifa (sequência opcional com vTarifAplic)</summary>
        [XmlElement("motDifTarif")]
        public MotivoDiferencaTarifa? motDifTarif { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="motDifTarif"/> deve ser serializado.</summary>
        public bool motDifTarifSpecified { get { return motDifTarif.HasValue; } }
    }
}
