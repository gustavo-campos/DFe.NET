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
    /// <summary>gDif - Tipo Diferimento (TDif do DFeTiposBasicos): usado em gIBSUF (#8), gIBSMun (#20) e gCBS (#33) (NT 2026.002 v1.01a seção 5).</summary>
    [Serializable]
    public class Dif
    {
        /// <summary>#9/#21/#34 (NT 2026.002 v1.01a seção 5) - pDif - Percentual do diferimento (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pDif { get; set; }

        /// <summary>Proxy de serialização de <see cref="pDif"/>.</summary>
        [XmlElement("pDif")]
        public string ProxypDif
        {
            get { return FormatacaoDecimal.Formatar(pDif, 2, 4, "pDif"); }
            set { pDif = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#10/#22/#35 (NT 2026.002 v1.01a seção 5) - vDif - Valor do diferimento (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vDif { get; set; }

        /// <summary>Proxy de serialização de <see cref="vDif"/>.</summary>
        [XmlElement("vDif")]
        public string ProxyvDif
        {
            get { return FormatacaoDecimal.Formatar(vDif, 2, 2, "vDif"); }
            set { vDif = FormatacaoDecimal.Ler(value); }
        }
    }
}
