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
    /// <summary>#81 - gGrContrat - Grupo de grandezas contratadas.</summary>
    [Serializable]
    public class GGrContrat
    {
        /// <summary>#82 - nContrat - Número de referência da grandeza contratada (01 a 20)</summary>
        [XmlAttribute("nContrat")]
        public string nContrat { get; set; }

        /// <summary>#83 - tpGrContrat - Tipo de grandeza contratada</summary>
        [XmlElement("tpGrContrat")]
        public GrandezaContratada tpGrContrat { get; set; }

        /// <summary>#84 - tpPosTar - Tipo de posto tarifário contratado</summary>
        [XmlElement("tpPosTar")]
        public PostoTarifario tpPosTar { get; set; }

        /// <summary>#85 - qUnidContrat - Quantidade contratada em kW ou kWh (TDec_1302_1306)</summary>
        [XmlIgnore]
        public decimal qUnidContrat { get; set; }

        /// <summary>Proxy de serialização de <see cref="qUnidContrat"/>.</summary>
        [XmlElement("qUnidContrat")]
        public string ProxyqUnidContrat
        {
            get { return FormatacaoDecimal.Formatar(qUnidContrat, 2, 6, "qUnidContrat"); }
            set { qUnidContrat = FormatacaoDecimal.Ler(value); }
        }
    }
}
