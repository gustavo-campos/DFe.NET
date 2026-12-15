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
    /// <summary>#62 (NT 2026.002 v1.01a seção 5) - gEstornoCred - Tipo Estorno de Crédito (TEstornoCred do DFeTiposBasicos).</summary>
    [Serializable]
    public class EstornoCred
    {
        /// <summary>#63 (NT 2026.002 v1.01a seção 5) - vIBSEstCred - Valor do IBS a ser estornado (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vIBSEstCred { get; set; }

        /// <summary>Proxy de serialização de <see cref="vIBSEstCred"/>.</summary>
        [XmlElement("vIBSEstCred")]
        public string ProxyvIBSEstCred
        {
            get { return FormatacaoDecimal.Formatar(vIBSEstCred, 2, 2, "vIBSEstCred"); }
            set { vIBSEstCred = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#64 (NT 2026.002 v1.01a seção 5) - vCBSEstCred - Valor da CBS a ser estornada (TDec1302RTC)</summary>
        [XmlIgnore]
        public decimal vCBSEstCred { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCBSEstCred"/>.</summary>
        [XmlElement("vCBSEstCred")]
        public string ProxyvCBSEstCred
        {
            get { return FormatacaoDecimal.Formatar(vCBSEstCred, 2, 2, "vCBSEstCred"); }
            set { vCBSEstCred = FormatacaoDecimal.Ler(value); }
        }
    }
}
