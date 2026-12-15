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
using NFCom.Classes.Flags;
using NFCom.Classes.Formatacao;

namespace NFCom.Classes.Informacoes
{
    /// <summary>#131 - ICMS51 - Tributação com Diferimento (exigência das informações do ICMS diferido a critério de cada UF).</summary>
    [Serializable]
    public class ICMS51
    {
        /// <summary>Cria a instância de <see cref="ICMS51"/> com CST = 51.</summary>
        public ICMS51()
        {
            CST = SituacaoTributariaICMSNFCom.Cst51;
        }

        /// <summary>#132 - CST - Classificação Tributária do serviço: 51 - Diferimento</summary>
        [XmlElement("CST")]
        public SituacaoTributariaICMSNFCom CST { get; set; }

        /// <summary>#134 - vICMSDeson - Valor do ICMS de desoneração (TDec_1302; sequência XML opcional #133 com cBenef)</summary>
        [XmlIgnore]
        public decimal? vICMSDeson { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMSDeson"/>.</summary>
        [XmlElement("vICMSDeson")]
        public string ProxyvICMSDeson
        {
            get { return FormatacaoDecimal.Formatar(vICMSDeson, 2, 2, "vICMSDeson"); }
            set { vICMSDeson = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#135 - cBenef - Código de Benefício Fiscal na UF aplicado ao item (8 ou 10 posições; obrigatório junto com vICMSDeson)</summary>
        [XmlElement("cBenef")]
        public string cBenef { get; set; }
    }
}
