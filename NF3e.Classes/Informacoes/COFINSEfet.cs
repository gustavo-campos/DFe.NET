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
using NF3e.Classes.Formatacao;

namespace NF3e.Classes.Informacoes
{
    /// <summary>#224 - COFINSEfet - Dados da COFINS efetiva.</summary>
    [Serializable]
    public class COFINSEfet
    {
        /// <summary>#225 - vBCCOFINSEfet - Valor da BC da COFINS efetiva (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vBCCOFINSEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBCCOFINSEfet"/>.</summary>
        [XmlElement("vBCCOFINSEfet")]
        public string ProxyvBCCOFINSEfet
        {
            get { return FormatacaoDecimal.Formatar(vBCCOFINSEfet, 2, 2, "vBCCOFINSEfet"); }
            set { vBCCOFINSEfet = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#226 - pCOFINSEfet - Alíquota da COFINS efetiva (TDec_0302a04)</summary>
        [XmlIgnore]
        public decimal pCOFINSEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="pCOFINSEfet"/>.</summary>
        [XmlElement("pCOFINSEfet")]
        public string ProxypCOFINSEfet
        {
            get { return FormatacaoDecimal.Formatar(pCOFINSEfet, 2, 4, "pCOFINSEfet"); }
            set { pCOFINSEfet = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#227 - vCOFINSEfet - Valor da COFINS efetiva (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vCOFINSEfet { get; set; }

        /// <summary>Proxy de serialização de <see cref="vCOFINSEfet"/>.</summary>
        [XmlElement("vCOFINSEfet")]
        public string ProxyvCOFINSEfet
        {
            get { return FormatacaoDecimal.Formatar(vCOFINSEfet, 2, 2, "vCOFINSEfet"); }
            set { vCOFINSEfet = FormatacaoDecimal.Ler(value); }
        }
    }
}
