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

namespace NFAg.Classes.Informacoes
{
    /// <summary>#293 - gAnalise - Grupo de informações de um item analisado (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class GAnaliseNFAg
    {
        /// <summary>#294 - xItemAnalisado - Nome do item analisado (2-60)</summary>
        [XmlElement("xItemAnalisado")]
        public string xItemAnalisado { get; set; }

        /// <summary>#295 - nAmostraMinima - Número de amostras mínimo (4 dígitos; opcional)</summary>
        [XmlElement("nAmostraMinima")]
        public string nAmostraMinima { get; set; }

        /// <summary>#296 - nAmostraAnalisada - Número de amostras analisadas (4 dígitos; opcional)</summary>
        [XmlElement("nAmostraAnalisada")]
        public string nAmostraAnalisada { get; set; }

        /// <summary>#297 - nAmostraFPadrao - Número de amostras fora do padrão (4 dígitos; opcional)</summary>
        [XmlElement("nAmostraFPadrao")]
        public string nAmostraFPadrao { get; set; }

        /// <summary>#298 - nAmostraDPadrao - Número de amostras dentro do padrão (4 dígitos; opcional)</summary>
        [XmlElement("nAmostraDPadrao")]
        public string nAmostraDPadrao { get; set; }

        /// <summary>#299 - nMediaMensal - Média mensal dos valores da análise (2-60; opcional)</summary>
        [XmlElement("nMediaMensal")]
        public string nMediaMensal { get; set; }

        /// <summary>#300 - xValorReferencia - Valor de referência (2-60; opcional)</summary>
        [XmlElement("xValorReferencia")]
        public string xValorReferencia { get; set; }
    }
}
