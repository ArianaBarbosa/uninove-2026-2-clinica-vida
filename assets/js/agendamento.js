console.log('agendamento.js carregado');

const form = document.querySelector('#form-agendamento');

if (form) {
  const cpf = document.querySelector('#cpf');
  const data = document.querySelector('#data');
  const horario = document.querySelector('#horario');
  const nome = document.querySelector('#nome');
  const especialidade = document.querySelector('#especialidade');
  const avisoCpf = document.querySelector('#aviso-cpf');
  const avisoData = document.querySelector('#aviso-data');
  const avisoHorario = document.querySelector('#aviso-horario');
  const resumo = document.querySelector('#resumo-agendamento');

  function validarCpf(campo, aviso) {
    const digitos = campo.value.replace(/\D/g, '');
    const valido = digitos.length === 11;
    aviso.textContent = valido ? '' : 'O CPF precisa ter 11 dígitos.';
    campo.classList.toggle('campo-invalido', !valido);
    return valido;
  }

  function validarData(campo, aviso) {
    const hoje = new Date();
    hoje.setHours(0, 0, 0, 0);
    const escolhida = new Date(`${campo.value}T00:00:00`);
    const valida = !Number.isNaN(escolhida.getTime()) && escolhida > hoje;
    aviso.textContent = valida ? '' : 'A consulta precisa ser em uma data futura.';
    campo.classList.toggle('campo-invalido', !valida);
    return valida;
  }

  function validarHorario(campo, aviso) {
    const [horas, minutos] = campo.value.split(':').map(Number);
    const totalMinutos = (horas * 60) + minutos;
    const valido = Number.isFinite(totalMinutos) && totalMinutos >= 7 * 60 && totalMinutos < 19 * 60;
    aviso.textContent = valido ? '' : 'A Clínica Vida+ atende das 07h às 19h.';
    campo.classList.toggle('campo-invalido', !valido);
    return valido;
  }

  // A validação nativa pode bloquear o evento submit antes do JavaScript
  // quando CPF ou horário não atendem aos atributos HTML da aula anterior.
  cpf.addEventListener('invalid', () => validarCpf(cpf, avisoCpf));
  horario.addEventListener('invalid', () => validarHorario(horario, avisoHorario));

  form.addEventListener('submit', (event) => {
    event.preventDefault();

    const resultados = [
      validarCpf(cpf, avisoCpf),
      validarData(data, avisoData),
      validarHorario(horario, avisoHorario),
    ];
    if (resultados.includes(false)) {
      resumo.classList.add('oculto');
      return;
    }

    if (!form.checkValidity()) {
      form.reportValidity();
      resumo.classList.add('oculto');
      return;
    }

    resumo.textContent = `${nome.value} agendou ${especialidade.options[especialidade.selectedIndex].text} em ${data.value} às ${horario.value}.`;
    resumo.classList.remove('oculto');
  });
}

const busca = document.querySelector('#busca-especialidade');
const cards = document.querySelectorAll('.lista-especialidades li');

if (busca) {
  busca.addEventListener('input', () => {
    const termo = busca.value.trim().toLowerCase();
    cards.forEach((card) => {
      const nomeEspecialidade = card.textContent.toLowerCase();
      card.classList.toggle('oculto', !nomeEspecialidade.includes(termo));
    });
  });
}
