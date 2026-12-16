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
    /// <summary>#4 (NT 2026.002 v1.01a seção 5) - gIBSCBS - Tipo CBS IBS Completo (TCIBS do DFeTiposBasicos).</summary>
    [Serializable]
    public class CIBS
    {
        /// <summary>#5 (NT 2026.002 v1.01a seção 5) - vBC - Valor da Base de cálculo comum a IBS/CBS (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vBC { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBC"/>.</summary>
        [XmlElement("vBC")]
        public string ProxyvBC
        {
            get { return FormatacaoDecimal.Formatar(vBC, 2, 2, "vBC"); }
            set { vBC = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#6 (NT 2026.002 v1.01a seção 5) - gIBSUF - Grupo de informações do IBS de competência das Unidades Federadas (ver <see cref="GIBSUF"/>)</summary>
        [XmlElement("gIBSUF")]
        public GIBSUF gIBSUF { get; set; }

        /// <summary>#18 (NT 2026.002 v1.01a seção 5) - gIBSMun - Grupo de informações do IBS de competência do município (ver <see cref="GIBSMun"/>)</summary>
        [XmlElement("gIBSMun")]
        public GIBSMun gIBSMun { get; set; }

        /// <summary>#30 (NT 2026.002 v1.01a seção 5) - vIBS - Valor do IBS, soma de vIBSUF e vIBSMun (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vIBS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIBS"/>.</summary>
        [XmlElement("vIBS")]
        public string ProxyvIBS
        {
            get { return FormatacaoDecimal.Formatar(vIBS, 2, 2, "vIBS"); }
            set { vIBS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#31 (NT 2026.002 v1.01a seção 5) - gCBS - Grupo de informações da CBS (ver <see cref="GCBS"/>)</summary>
        [XmlElement("gCBS")]
        public GCBS gCBS { get; set; }

        /// <summary>#46 (NT 2026.002 v1.01a seção 5) - gTribRegular - Grupo de informações da Tributação Regular: como seria a tributação caso não cumprida a condição resolutória/suspensiva (TTribRegular; opcional) (ver <see cref="TribRegular"/>)</summary>
        [XmlElement("gTribRegular")]
        public TribRegular gTribRegular { get; set; }

        /// <summary>#55 (NT 2026.002 v1.01a seção 5) - gTribCompraGov - Grupo de informações da composição do valor do IBS e da CBS em compras governamentais (TTribCompraGov; opcional) (ver <see cref="TribCompraGov"/>)</summary>
        [XmlElement("gTribCompraGov")]
        public TribCompraGov gTribCompraGov { get; set; }
    }
}
