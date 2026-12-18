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
    /// <summary>#247 - gContab - Grupo de informações contábeis.</summary>
    [Serializable]
    public class GContab
    {
        /// <summary>#248 - cContab - Código do lançamento contábil (9-13)</summary>
        [XmlElement("cContab")]
        public string cContab { get; set; }

        /// <summary>#249 - xContab - Descrição do lançamento contábil (1-100)</summary>
        [XmlElement("xContab")]
        public string xContab { get; set; }

        /// <summary>#250 - vContab - Valor do lançamento contábil (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vContab { get; set; }

        /// <summary>Proxy de serialização de <see cref="vContab"/>.</summary>
        [XmlElement("vContab")]
        public string ProxyvContab
        {
            get { return FormatacaoDecimal.Formatar(vContab, 2, 2, "vContab"); }
            set { vContab = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#251 - tpLanc - Tipo de lançamento: D - Débito; C - Crédito</summary>
        [XmlElement("tpLanc")]
        public TipoLancamentoContabil tpLanc { get; set; }
    }
}
