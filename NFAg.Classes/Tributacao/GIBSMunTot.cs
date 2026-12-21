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
using NFAg.Classes.Formatacao;

namespace NFAg.Classes.Tributacao
{
    /// <summary>#7 (MOC Anexo I 1.00l, §3, grupo total/IBSCBSTot) - IBSCBSTot/gIBS/gIBSMun - Totalização do IBS de competência Municipal.</summary>
    [Serializable]
    public class GIBSMunTot
    {
        /// <summary>#8 (MOC Anexo I 1.00l, §3, grupo total/IBSCBSTot) - vDif - Total do Diferimento (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vDif { get; set; }

        /// <summary>Proxy de serialização de <see cref="vDif"/>.</summary>
        [XmlElement("vDif")]
        public string ProxyvDif
        {
            get { return FormatacaoDecimal.Formatar(vDif, 2, 2, "vDif"); }
            set { vDif = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#9 (MOC Anexo I 1.00l, §3, grupo total/IBSCBSTot) - vDevTrib - Total de devoluções de tributo IBS Municipal (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vDevTrib { get; set; }

        /// <summary>Proxy de serialização de <see cref="vDevTrib"/>.</summary>
        [XmlElement("vDevTrib")]
        public string ProxyvDevTrib
        {
            get { return FormatacaoDecimal.Formatar(vDevTrib, 2, 2, "vDevTrib"); }
            set { vDevTrib = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#10 (MOC Anexo I 1.00l, §3, grupo total/IBSCBSTot) - vIBSMun - Valor total do IBS Municipal (TDec1302RTC)</summary>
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
