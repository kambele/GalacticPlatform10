(() => {
    const formatNumber = new Intl.NumberFormat();

    function drawRegistrations(element, data) {
        const chart = window.echarts.init(element);
        chart.setOption({
            animation: false,
            color: ["#3478cd", "#2b8d72"],
            grid: { left: 8, right: 12, top: 28, bottom: 56, containLabel: true },
            legend: { bottom: 0 },
            tooltip: { trigger: "axis", renderMode: "richText", confine: true },
            xAxis: {
                type: "category",
                data: data.labels,
                axisLabel: { hideOverlap: true, color: "#526478" },
                axisTick: { show: false }
            },
            yAxis: {
                type: "value",
                minInterval: 1,
                axisLabel: { color: "#526478", formatter: value => formatNumber.format(value) },
                splitLine: { lineStyle: { color: "#e5ecf4" } }
            },
            series: data.series.map(series => ({
                name: series.name,
                type: "line",
                data: series.values,
                symbolSize: 7,
                lineStyle: { width: 2 },
                areaStyle: { opacity: 0.075 }
            }))
        });
        return () => chart.resize();
    }

    function drawBreakdown(element, data) {
        const d3 = window.d3;
        const values = data.series[0].values;
        const svg = d3.select(element).append("svg");
        return (width, height) => {
            svg.attr("viewBox", `0 0 ${width} ${height}`);
            svg.selectAll("*").remove();

            const labelWidth = Math.min(174, Math.round(width * 0.32));
            const plotWidth = Math.max(1, width - labelWidth - 39);
            const scale = d3.scale.linear()
                .domain([0, Math.max(1, d3.max(values))]).nice()
                .range([0, plotWidth]);
            const row = d3.scale.ordinal()
                .domain(d3.range(values.length))
                .rangeRoundBands([3, height - 29], 0.3);
            const series = svg.selectAll("g.chart-bar")
                .data(values).enter().append("g")
                .attr("transform", (_, index) => `translate(${labelWidth},${row(index)})`);
            series.append("rect")
                .attr("width", value => scale(value))
                .attr("height", row.rangeBand())
                .attr("rx", 3)
                .attr("fill", "#4387d1");
            series.append("text")
                .attr("class", "admin-d3-label")
                .attr("x", -8).attr("y", row.rangeBand() / 2)
                .attr("dy", ".35em").attr("text-anchor", "end")
                .text((_, index) => {
                    const label = data.labels[index];
                    const limit = Math.max(8, Math.floor(labelWidth / 7));
                    return label.length > limit ? label.slice(0, limit - 1) + "…" : label;
                })
                .append("title").text((_, index) => data.labels[index]);
            series.append("text")
                .attr("class", "admin-d3-label")
                .attr("x", value => scale(value) + 5).attr("y", row.rangeBand() / 2).attr("dy", ".35em")
                .text(value => formatNumber.format(value));
            svg.append("g")
                .attr("class", "admin-d3-axis")
                .attr("transform", `translate(${labelWidth},${height - 24})`)
                .call(d3.svg.axis().scale(scale).orient("bottom")
                    .tickValues(scale.ticks(4).filter(Number.isInteger))
                    .tickFormat(value => formatNumber.format(value)).tickSize(0).tickPadding(7));
        };
    }

    function drawModuleStatus(element, data) {
        const values = data.series[0].values;
        const total = values.reduce((sum, value) => sum + value, 0);
        const chart = window.c3.generate({
            bindto: window.d3.select(element),
            size: { height: element.clientHeight },
            data: {
                columns: data.labels.map((label, index) => [label, values[index]]),
                type: "donut"
            },
            donut: { title: formatNumber.format(total), label: { show: false }, width: 22 },
            legend: { show: false },
            color: { pattern: ["#268468", "#90a7bd"] },
            tooltip: { format: { value: value => formatNumber.format(value) } },
            transition: { duration: 0 }
        });
        return (width, height) => chart.resize({ width, height });
    }

    const renderers = { echarts: drawRegistrations, d3: drawBreakdown, c3: drawModuleStatus };
    for (const element of document.querySelectorAll("[data-workspace-chart]")) {
        try {
            const data = JSON.parse(element.dataset.chartValues);
            const redraw = renderers[element.dataset.workspaceChart](element, data);
            let measuredWidth;
            let measuredHeight;
            const resize = () => {
                const width = element.clientWidth;
                const height = element.clientHeight;
                if (width === measuredWidth && height === measuredHeight) return;
                if (!width || !height) return;
                measuredWidth = width;
                measuredHeight = height;
                redraw(width, height);
            };
            resize();
            if (window.ResizeObserver) new ResizeObserver(resize).observe(element);
            else window.addEventListener("resize", resize);
        } catch {
            element.hidden = true;
            element.parentElement.querySelector("[data-chart-unavailable]").hidden = false;
        }
    }
})();
