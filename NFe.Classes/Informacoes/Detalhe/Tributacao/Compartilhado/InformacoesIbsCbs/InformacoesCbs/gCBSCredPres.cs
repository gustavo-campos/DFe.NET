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

using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao.Compartilhado.InformacoesIbsCbs.InformacoesCbs
{
    public class gCBSCredPres
    {
        private decimal _pCredPres;
        private decimal _vCredPres;
        private decimal _vCredPresCondSus;
        private bool? _vCredPresCondSusSpecified;
        
        /// <summary>
        ///     UB79 - Código de Classificação do Crédito Presumido
        /// </summary>
        public int cCredPres { get; set; }

        /// <summary>
        ///     UB80 - Percentual do Crédito Presumido
        /// </summary>
        public decimal pCredPres
        {
            get => _pCredPres.Arredondar(4);
            set => _pCredPres = value.Arredondar(4);
        }

        /// <summary>
        ///     UB81 - Valor do Crédito Presumido
        /// </summary>
        public decimal vCredPres
        {
            get => _vCredPres.Arredondar(2);
            set => _vCredPres = value.Arredondar(2);
        }

        /// <summary>
        ///     UB82 - Valor do Crédito Presumido em condição suspensiva
        /// </summary>
        public decimal vCredPresCondSus
        {
            get => _vCredPresCondSus.Arredondar(2);
            set => _vCredPresCondSus = value.Arredondar(2);
        }

        /// <summary>
        ///     cCredPres não existe em TCredPres no leiaute atual (o código fica em gCredPresOper/cCredPres).
        ///     Só é serializado quando informado (compatibilidade com quem ainda preenche o campo).
        /// </summary>
        public bool ShouldSerializecCredPres() => cCredPres != 0;

        /// <summary>
        ///     TCredPres tem choice entre vCredPres e vCredPresCondSus. Indica se o valor é em condição
        ///     suspensiva, isto é, se o XML leva vCredPresCondSus (e omite vCredPres).
        ///     <para>
        ///     Sem atribuição explícita vale a regra anterior: vCredPresCondSus é emitido quando diferente de zero.
        ///     Atribua true para emitir vCredPresCondSus mesmo zerado (crédito em condição suspensiva de valor 0),
        ///     ou false para emitir vCredPres mesmo com vCredPresCondSus preenchido.
        ///     </para>
        ///     <para>
        ///     Padrão "Specified" do XmlSerializer: na leitura do XML fica true quando vCredPresCondSus está
        ///     presente, então ida e volta preservam a escolha também para o valor zero.
        ///     </para>
        /// </summary>
        [XmlIgnore]
        public bool vCredPresCondSusSpecified
        {
            get => _vCredPresCondSusSpecified ?? vCredPresCondSus != 0;
            set => _vCredPresCondSusSpecified = value;
        }

        /// <inheritdoc cref="vCredPresCondSusSpecified"/>
        public bool ShouldSerializevCredPres() => !vCredPresCondSusSpecified;

        /// <inheritdoc cref="vCredPresCondSusSpecified"/>
        public bool ShouldSerializevCredPresCondSus() => vCredPresCondSusSpecified;
    }
}