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
using System.Collections.Generic;
using System.Xml.Serialization;
using NFAg.Classes.Formatacao;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#281 - gHistCons - Histórico de consumo (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class GHistConsNFAg
    {
        /// <summary>#282 - xHistorico - Nome do histórico para exibição, ex.: "Consumo Meses Anteriores" (2-60)</summary>
        [XmlElement("xHistorico")]
        public string xHistorico { get; set; }

        /// <summary>#283 - gCons - Consumo (1-13) (ver <see cref="GConsNFAg"/>)</summary>
        [XmlElement("gCons")]
        public List<GConsNFAg> gCons { get; set; }

        /// <summary>#290 - medMensal - Média mensal de consumo (TDec_1302_1304)</summary>
        [XmlIgnore]
        public decimal medMensal { get; set; }

        /// <summary>Proxy de serialização de <see cref="medMensal"/>.</summary>
        [XmlElement("medMensal")]
        public string ProxymedMensal
        {
            get { return FormatacaoDecimal.Formatar(medMensal, 2, 4, "medMensal"); }
            set { medMensal = FormatacaoDecimal.Ler(value); }
        }
    }
}
