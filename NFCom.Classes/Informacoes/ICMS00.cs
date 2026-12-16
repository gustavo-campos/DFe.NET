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
    /// <summary>#106 - ICMS00 - Prestação sujeita à tributação normal do ICMS (tributada integralmente).</summary>
    [Serializable]
    public class ICMS00
    {
        /// <summary>Cria a instância de <see cref="ICMS00"/> com CST = 00.</summary>
        public ICMS00()
        {
            CST = SituacaoTributariaICMSNFCom.Cst00;
        }

        /// <summary>#107 - CST - Classificação Tributária do Serviço: 00 - tributação normal ICMS</summary>
        [XmlElement("CST")]
        public SituacaoTributariaICMSNFCom CST { get; set; }

        /// <summary>#108 - vBC - Valor da BC do ICMS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vBC { get; set; }

        /// <summary>Proxy de serialização de <see cref="vBC"/>.</summary>
        [XmlElement("vBC")]
        public string ProxyvBC
        {
            get { return FormatacaoDecimal.Formatar(vBC, 2, 2, "vBC"); }
            set { vBC = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#109 - pICMS - Alíquota do ICMS (TDec_0302)</summary>
        [XmlIgnore]
        public decimal pICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="pICMS"/>.</summary>
        [XmlElement("pICMS")]
        public string ProxypICMS
        {
            get { return FormatacaoDecimal.Formatar(pICMS, 2, 2, "pICMS"); }
            set { pICMS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#110 - vICMS - Valor do ICMS (TDec_1302)</summary>
        [XmlIgnore]
        public decimal vICMS { get; set; }

        /// <summary>Proxy de serialização de <see cref="vICMS"/>.</summary>
        [XmlElement("vICMS")]
        public string ProxyvICMS
        {
            get { return FormatacaoDecimal.Formatar(vICMS, 2, 2, "vICMS"); }
            set { vICMS = FormatacaoDecimal.Ler(value); }
        }

        /// <summary>#112 - pFCP - Percentual de ICMS relativo ao Fundo de Combate à Pobreza (FCP) (TDec_0302a04Opc; sequência XML opcional #111 com vFCP)</summary>
        [XmlIgnore]
        public decimal? pFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="pFCP"/>.</summary>
        [XmlElement("pFCP")]
        public string ProxypFCP
        {
            get { return FormatacaoDecimal.Formatar(pFCP, 2, 4, "pFCP"); }
            set { pFCP = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#113 - vFCP - Valor do ICMS relativo ao Fundo de Combate à Pobreza (FCP) (TDec_1302; obrigatório junto com pFCP)</summary>
        [XmlIgnore]
        public decimal? vFCP { get; set; }

        /// <summary>Proxy de serialização de <see cref="vFCP"/>.</summary>
        [XmlElement("vFCP")]
        public string ProxyvFCP
        {
            get { return FormatacaoDecimal.Formatar(vFCP, 2, 2, "vFCP"); }
            set { vFCP = FormatacaoDecimal.LerOpcional(value); }
        }
    }
}
