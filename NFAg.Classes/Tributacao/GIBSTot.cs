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
    /// <summary>#2 (MOC Anexo I 1.00l, §3, grupo total/IBSCBSTot) - IBSCBSTot/gIBS - Totalização do IBS.</summary>
    [Serializable]
    public class GIBSTot
    {
        /// <summary>#3 (MOC Anexo I 1.00l, §3, grupo total/IBSCBSTot) - gIBSUF - Totalização do IBS de competência da UF (ver <see cref="GIBSUFTot"/>)</summary>
        [XmlElement("gIBSUF")]
        public GIBSUFTot gIBSUF { get; set; }

        /// <summary>#7 (MOC Anexo I 1.00l, §3, grupo total/IBSCBSTot) - gIBSMun - Totalização do IBS de competência Municipal (ver <see cref="GIBSMunTot"/>)</summary>
        [XmlElement("gIBSMun")]
        public GIBSMunTot gIBSMun { get; set; }

        /// <summary>#11 (MOC Anexo I 1.00l, §3, grupo total/IBSCBSTot) - vIBS - Valor total do IBS (IBS UF + IBS Mun) (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vIBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIBS"/>.</summary>
        [XmlElement("vIBS")]
        public string ProxyvIBS
        {
            get { return FormatacaoDecimal.Formatar(vIBS, 2, 2, "vIBS"); }
            set { vIBS = FormatacaoDecimal.Ler(value); }
        }
    }
}
