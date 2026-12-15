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
    /// <summary>#18 (NT 2026.002 v1.01a seção 5) - gIBSMun - Grupo de informações do IBS de competência do município (grupo interno de TCIBS).</summary>
    [Serializable]
    public class GIBSMun
    {
        /// <summary>#19 (NT 2026.002 v1.01a seção 5) - pIBSMun - Alíquota do IBS Municipal, em percentual (TDec_0302_04RTC)</summary>
        [XmlIgnore]
        public decimal pIBSMun { get; set; }

        /// <summary>Proxy de serialização de <see cref="pIBSMun"/>.</summary>
        [XmlElement("pIBSMun")]
        public string ProxypIBSMun
        {
            get { return FormatacaoDecimal.Formatar(pIBSMun, 2, 4, "pIBSMun"); }
            set { pIBSMun = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#20 (NT 2026.002 v1.01a seção 5) - gDif - Grupo de campos do diferimento (TDif; opcional) (ver <see cref="Dif"/>)</summary>
        [XmlElement("gDif")]
        public Dif gDif { get; set; }

        /// <summary>#23 (NT 2026.002 v1.01a seção 5) - gDevTrib - Grupo de informações da devolução do tributo (TDevTrib; opcional) (ver <see cref="DevTrib"/>)</summary>
        [XmlElement("gDevTrib")]
        public DevTrib gDevTrib { get; set; }

        /// <summary>#26 (NT 2026.002 v1.01a seção 5) - gRed - Grupo de informações da redução de alíquota (TRed; opcional) (ver <see cref="Red"/>)</summary>
        [XmlElement("gRed")]
        public Red gRed { get; set; }

        /// <summary>#29 (NT 2026.002 v1.01a seção 5) - vIBSMun - Valor do IBS de competência do município (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vIBSMun { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIBSMun"/>.</summary>
        [XmlElement("vIBSMun")]
        public string ProxyvIBSMun
        {
            get { return FormatacaoDecimal.Formatar(vIBSMun, 2, 2, "vIBSMun"); }
            set { vIBSMun = FormatacaoDecimal.Ler(value); }
        }
    }
}
