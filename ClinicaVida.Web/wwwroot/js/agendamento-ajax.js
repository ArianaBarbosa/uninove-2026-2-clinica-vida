const especialidade = document.querySelector("#especialidadeId");
const medico = document.querySelector("#medicoId");
const data = document.querySelector("#data");
const caixa = document.querySelector("#horarios");
const horarioEscolhido = document.querySelector("#horarioEscolhido");

async function buscarJson(url) {
  const resposta = await fetch(url);

  if (!resposta.ok) {
    throw new Error(`O servidor respondeu ${resposta.status}`);
  }

  return await resposta.json();
}

if (especialidade) {
  especialidade.addEventListener("change", async () => {
    medico.innerHTML = "<option value=''>Carregando...</option>";

    try {
      const url =
        `/Consultas/MedicosPorEspecialidade?especialidadeId=${especialidade.value}`;
      const medicos = await buscarJson(url);

      medico.innerHTML = "<option value=''>Selecione o médico</option>";
      for (const m of medicos) {
        const opcao = document.createElement("option");
        opcao.value = m.id;
        opcao.textContent = `${m.nome} (${m.crm})`;
        medico.appendChild(opcao);
      }
    } catch (erro) {
      console.error(erro);
      medico.innerHTML = "<option value=''>Não foi possível carregar</option>";
    }
  });
}

function desenharHorarios(horarios) {
  caixa.innerHTML = "";
  horarioEscolhido.value = "";

  if (horarios.length === 0) {
    caixa.innerHTML =
      "<p class='vazio'>Nenhum horário livre nesta data. Escolha outro dia.</p>";
    return;
  }

  for (const h of horarios) {
    const botao = document.createElement("button");
    botao.type = "button";
    botao.className = "horario";
    botao.textContent = h;

    botao.addEventListener("click", () => {
      caixa.querySelectorAll(".horario")
        .forEach(b => b.classList.remove("selecionado"));
      botao.classList.add("selecionado");
      horarioEscolhido.value = h;
    });

    caixa.appendChild(botao);
  }
}

async function carregarHorarios() {
  if (!medico.value || !data.value) {
    caixa.innerHTML = "";
    return;
  }

  caixa.innerHTML = "<p class='carregando'>Carregando horários...</p>";

  try {
    const url =
      `/Consultas/HorariosDisponiveis?medicoId=${medico.value}&data=${data.value}`;
    desenharHorarios(await buscarJson(url));
  } catch (erro) {
    console.error(erro);
    caixa.innerHTML =
      "<p class='erro'>Não foi possível carregar os horários. Tente novamente.</p>";
  }
}

if (data) {
  data.addEventListener("change", carregarHorarios);
}

if (data && medico && medico.tagName === "SELECT") {
  medico.addEventListener("change", carregarHorarios);
}
