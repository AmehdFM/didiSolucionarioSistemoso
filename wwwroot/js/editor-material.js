import mermaid from "https://cdn.jsdelivr.net/npm/mermaid@11.4.1/dist/mermaid.esm.min.mjs";

mermaid.initialize({ startOnLoad: false, securityLevel: "strict", suppressErrorRendering: true });

const formulario = document.getElementById("editor-material");
const campo = document.getElementById("campo");
const editores = formulario.querySelectorAll("textarea[data-campo]");
const vistaPrevia = document.getElementById("vista-previa");
const estado = document.getElementById("estado-previa");
let temporizador;
let version = 0;

async function actualizarVistaPrevia() {
    const actual = ++version;
    const editor = Array.from(editores).find(editor => editor.dataset.campo === campo.value);
    const datos = new FormData();
    datos.set("contenido", editor.value);

    try {
        const respuesta = await fetch(formulario.dataset.previewUrl, { method: "POST", body: datos });
        if (!respuesta.ok) throw new Error();
        const html = await respuesta.text();
        if (actual !== version) return;

        const resultado = document.createElement("div");
        resultado.innerHTML = html;
        renderMathInElement(resultado, {
            delimiters: [
                { left: "\\[", right: "\\]", display: true },
                { left: "\\(", right: "\\)", display: false }
            ],
            throwOnError: false
        });
        resultado.querySelectorAll("pre code").forEach(bloque => hljs.highlightElement(bloque));

        let indice = 0;
        let errorDiagrama = false;
        for (const bloque of resultado.querySelectorAll("pre.mermaid")) {
            try {
                const diagrama = await mermaid.render(`diagrama-${actual}-${indice++}`, bloque.textContent);
                bloque.innerHTML = diagrama.svg;
            } catch {
                errorDiagrama = true;
            }
        }

        if (actual !== version) return;
        vistaPrevia.replaceChildren(resultado);
        estado.textContent = errorDiagrama ? "Revisa la sintaxis del diagrama Mermaid." : "";
    } catch {
        if (actual === version) estado.textContent = "No se pudo actualizar la vista previa.";
    }
}

editores.forEach(editor => editor.addEventListener("input", () => {
    version++;
    clearTimeout(temporizador);
    temporizador = setTimeout(actualizarVistaPrevia, 300);
}));

campo.addEventListener("change", () => {
    clearTimeout(temporizador);
    editores.forEach(editor => editor.classList.toggle("d-none", editor.dataset.campo !== campo.value));
    actualizarVistaPrevia();
});

actualizarVistaPrevia();
