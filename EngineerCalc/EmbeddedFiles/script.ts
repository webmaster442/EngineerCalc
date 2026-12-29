class Frontend {
    private readonly _outputContainer: HTMLDivElement;
    private readonly _promptContainer: HTMLDivElement;
    private readonly _inputField: HTMLTextAreaElement;
    private readonly _submitButton: HTMLButtonElement;
    private readonly _sanitizer: Sanitizer;

    private _history: string[] = [];
    private _historyIndex: number = 0;

    constructor(outputName: string, promptName: string, inputName: string, submitButtonName: string) {
        const foundOutput = document.getElementById(outputName);
        const foundPrompt = document.getElementById(promptName);
        const foundInput = document.getElementById(inputName);
        const foundSubmitButton = document.getElementById(submitButtonName);

        if (!(foundOutput instanceof HTMLDivElement)) {
            throw new Error(`Output container '${outputName}' must be an existing div.`);
        }

        if (!(foundPrompt instanceof HTMLDivElement)) {
            throw new Error(`Prompt container '${promptName}' must be an existing div.`);
        }

        if (!(foundInput instanceof HTMLTextAreaElement)) {
            throw new Error(`Input field '${inputName}' must be an existing textarea.`);
        }

        if (!(foundSubmitButton instanceof HTMLButtonElement)) {
            throw new Error(`Submit button '${submitButtonName}' must be an existing button.`);
        }

        this._submitButton = foundSubmitButton;
        this._outputContainer = foundOutput;
        this._promptContainer = foundPrompt;
        this._inputField = foundInput;

        const config: SanitizerConfig = {
            attributes: [
                // html
                "class", "name", "open", "style",
                // svg
                "id", "lang", "tabindex", "role", "focusable", "xmlns",
                "xmlns:xlink", "xml:base", "xml:lang", "xml:space",
                // Presentation attributes
                "alignment-baseline", "baseline-shift", "clip", "clip-path", "clip-rule",
                "color", "color-interpolation", "color-interpolation-filters", "color-profile",
                "color-rendering", "cursor", "direction", "display", "dominant-baseline", "fill",
                "fill-opacity", "fill-rule", "filter", "flood-color", "flood-opacity", "font-family",
                "font-size", "font-size-adjust", "font-stretch", "font-style", "font-variant",
                "font-weight", "glyph-orientation-horizontal", "glyph-orientation-vertical",
                "image-rendering", "letter-spacing", "lighting-color", "marker-end", "marker-mid",
                "marker-start", "mask", "opacity", "overflow", "paint-order", "pointer-events",
                "shape-rendering", "stop-color", "stop-opacity", "stroke", "stroke-dasharray",
                "stroke-dashoffset", "stroke-linecap", "stroke-linejoin", "stroke-miterlimit",
                "stroke-opacity", "stroke-width", "text-anchor", "text-decoration", "text-rendering",
                "transform", "transform-origin", "unicode-bidi", "vector-effect", "visibility",
                "word-spacing", "writing-mode",
                // Geometry attributes
                "x", "y", "x1", "y1", "x2", "y2", "cx", "cy", "r", "rx", "ry", "width", "height", "d",
                "pathLength", "points", "viewBox", "preserveAspectRatio", "refX", "refY", "orient",
                "markerWidth", "markerHeight", "markerUnits",
                // Gradient attributes
                "gradientUnits", "gradientTransform", "spreadMethod", "fx", "fy", "fr", "offset",
                // Pattern attributes
                "patternUnits", "patternContentUnits", "patternTransform", "patternX", "patternY",
                "patternWidth", "patternHeight",
                // Mask and clip attributes
                "maskUnits", "maskContentUnits", "clipPathUnits",
                // Filter attributes
                "filterUnits", "primitiveUnits",
                "in", "in2", "result", "stdDeviation", "surfaceScale", "diffuseConstant", "specularConstant",
                "specularExponent", "kernelUnitLength", "order", "targetX", "targetY", "edgeMode", "kernelMatrix",
                "divisor", "bias", "preserveAlpha", "scale", "xChannelSelector", "yChannelSelector", "mode", "operator",
                "k1", "k2", "k3", "k4", "type", "values", "tableValues", "amplitude", "exponent", "intercept", "slope",
                "azimuth", "elevation", "pointsAtX", "pointsAtY", "pointsAtZ", "limitingConeAngle",
                // Animation attributes
                "attributeName", "attributeType", "begin", "dur", "end", "min", "max", "restart", "repeatCount",
                "repeatDur", "calcMode", "keyTimes", "keySplines", "from", "to", "by", "additive", "accumulate", "path", "keyPoints", "rotate",
            ],
        };

        this._sanitizer = new Sanitizer(config);
    }

    private async updatePrompt(): Promise<void> {
        const sanitized: HTMLDivElement = document.createElement("div");
        if (!("setHTML" in sanitized) || typeof sanitized.setHTML !== "function") {
            throw new Error("This browser does not support safe HTML sanitization.");
        }
        const response = await fetch("/prompt", {
            method: "GET",
        });

        if (!response.ok) {
            throw new Error(`Prompt request failed with status ${response.status}.`);
        }

        let responseText: string = await response.text();
        sanitized.setHTML(responseText, { sanitizer: this._sanitizer });
        this._promptContainer.innerHTML = sanitized.innerHTML;
    }

    private toggleLastResults(): void {
        const results = this._outputContainer.querySelectorAll<HTMLDetailsElement>('details[name="lastResult"]');
        results.forEach((result, index) => {
            result.open = index === results.length - 1;
        });
    }

    private HandleCommands(commands: string[]): void {
        
        if (commands.indexOf("clear") !== -1) {
            this._outputContainer.innerHTML = "";
        }
        else if (commands.indexOf("clearHistory") !== -1) {
            this._history = [];
            this._historyIndex = 0;
        }
    }

    private async makeRequest(): Promise<void> {
        const sanitized: HTMLDivElement = document.createElement("div");
        if (!("setHTML" in sanitized) || typeof sanitized.setHTML !== "function") {
            throw new Error("This browser does not support safe HTML sanitization.");
        }

        const response = await fetch("/execute", {
            method: "POST",
            headers: { "Content-Type": "text/plain; charset=utf-8" },
            body: this._inputField.value
        });

        if (!response.ok) {
            throw new Error(`Calculation request failed with status ${response.status}.`);
        }

        let responseText: string = await response.text();
        sanitized.setHTML(responseText, { sanitizer: this._sanitizer });

        const commands = Array.from(
            sanitized.querySelectorAll("div.cmd[data-cmd]"),
            (element) => element.getAttribute("data-cmd")
        ).filter((command): command is string => command !== null);

        this.HandleCommands(commands);

        this._outputContainer.append(...sanitized.childNodes);

        this.toggleLastResults();

        this.AddToHistory(this._inputField.value);
        this._inputField.value = "";
        this.updatePrompt();
        this._inputField.focus();
        //scroll to the bottom of the output container
        this._outputContainer.scrollTop = this._outputContainer.scrollHeight;
    }

    private AddToHistory(command: string): void {
        this._history.push(command);
        this._historyIndex = this._history.length;
    }

    private NextHistory(): void {
        let index = this._historyIndex + 1;
        index = index <= this._history.length -1 ? index : 0;
        this._inputField.value = this._history[index];
    }

    private PreviousHistory(): void {
        let index = this._historyIndex - 1;
        index = index >= 0 ? index : this._history.length - 1;
        this._inputField.value = this._history[index];
    }

    public initialize(): void {
        this._submitButton.addEventListener("click", () => {
            this.makeRequest().catch((error) => {
                alert(`Error during request: ${error}`);
            });
        });
        this._inputField.addEventListener("keydown", (event) => {
            if (event.key === "Enter" && !event.shiftKey && !event.isComposing) {
                event.preventDefault();
                this.makeRequest().catch((error) => {
                    alert(`Error during request: ${error}`);
                });
            }
            else if (event.key === "ArrowDown" && event.ctrlKey && !event.isComposing) {
                this.NextHistory();
            }
            else if (event.key === "ArrowUp" && event.ctrlKey && !event.isComposing) {
                this.PreviousHistory();
            }
        });
        this.updatePrompt();
        this._inputField.focus();
    }
}