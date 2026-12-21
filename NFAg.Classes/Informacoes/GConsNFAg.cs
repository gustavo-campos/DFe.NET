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
using NFAg.Classes.Flags;
using NFAg.Classes.Formatacao;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#283 - gCons - Consumo de um mês do histórico (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class GConsNFAg
    {
        /// <summary>#284 - CompetFat - Ano e mês de referência do faturamento (AAAAMM)</summary>
        [XmlElement("CompetFat")]
        public string CompetFat { get; set; }

        /// <summary>#285 - uMed - Unidade básica de medida: 1 - m³; 2 - Litro</summary>
        [XmlElement("uMed")]
        public UnidadeMedidaNFAg uMed { get; set; }

        /// <summary>#286 - qtdDias - Quantidade de dias de medição (5 dígitos, com zeros à esquerda; pattern [0-9]{5})</summary>
        [XmlElement("qtdDias")]
        public string qtdDias { get; set; }

        /// <summary>#287 - medDiaria - Média diária de consumo (TDec_1302_1304; opcional)</summary>
        [XmlIgnore]
        public decimal? medDiaria { get; set; }

        /// <summary>Proxy de serialização de <see cref="medDiaria"/>.</summary>
        [XmlElement("medDiaria")]
        public string ProxymedDiaria
        {
            get { return FormatacaoDecimal.Formatar(medDiaria, 2, 4, "medDiaria"); }
            set { medDiaria = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#288 - consumo - Consumo no mês (TDec_1302; opcional)</summary>
        [XmlIgnore]
        public decimal? consumo { get; set; }

        /// <summary>Proxy de serialização de <see cref="consumo"/>.</summary>
        [XmlElement("consumo")]
        public string Proxyconsumo
        {
            get { return FormatacaoDecimal.Formatar(consumo, 2, 2, "consumo"); }
            set { consumo = FormatacaoDecimal.LerOpcional(value); }
        }

        /// <summary>#289 - volFat - Volume faturado (TDec_1302)</summary>
        [XmlIgnore]
        public decimal volFat { get; set; }

        /// <summary>Proxy de serialização de <see cref="volFat"/>.</summary>
        [XmlElement("volFat")]
        public string ProxyvolFat
        {
            get { return FormatacaoDecimal.Formatar(volFat, 2, 2, "volFat"); }
            set { volFat = FormatacaoDecimal.Ler(value); }
        }
    }
}
