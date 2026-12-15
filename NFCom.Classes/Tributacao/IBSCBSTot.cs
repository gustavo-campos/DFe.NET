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
using NFCom.Classes.Formatacao;

namespace NFCom.Classes.Tributacao
{
    /// <summary>IBSCBSTot - Grupo de informações de totais da CBS/IBS (TIBSCBSTot do DFeTiposBasicos; NT 2025.001 v1.14a seção 7).</summary>
    [Serializable]
    public class IBSCBSTot
    {
        /// <summary>#1 (NT 2025.001 v1.14a seção 7) - vBCIBSCBS - Total da Base de cálculo do IBS/CBS (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vBCIBSCBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCIBSCBS"/>.</summary>
        [XmlElement("vBCIBSCBS")]
        public string ProxyvBCIBSCBS
        {
            get { return FormatacaoDecimal.Formatar(vBCIBSCBS, 2, 2, "vBCIBSCBS"); }
            set { vBCIBSCBS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#2 (NT 2025.001 v1.14a seção 7) - gIBS - Totalização do IBS (ver <see cref="GIBSTot"/>)</summary>
        [XmlElement("gIBS")]
        public GIBSTot gIBS { get; set; }

        /// <summary>#14 (NT 2025.001 v1.14a seção 7) - gCBS - Totalização da CBS (ver <see cref="GCBSTot"/>)</summary>
        [XmlElement("gCBS")]
        public GCBSTot gCBS { get; set; }

        /// <summary>#1 (NT 2026.005 v1.01 seção 7) - gTribSN - Grupo de totais do IBS e da CBS para o Simples Nacional (opcional) (ver <see cref="GTribSNTot"/>)</summary>
        [XmlElement("gTribSN")]
        public GTribSNTot gTribSN { get; set; }

        /// <summary>#18 (NT 2025.001 v1.14a seção 7) - gEstornoCred - Totalização do estorno de crédito (opcional) (ver <see cref="GEstornoCredTot"/>)</summary>
        [XmlElement("gEstornoCred")]
        public GEstornoCredTot gEstornoCred { get; set; }
    }
}
