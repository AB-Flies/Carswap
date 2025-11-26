const CHART_COLORS = {
    red: 'rgb(255, 99, 132)',
    orange: 'rgb(255, 159, 64)',
    yellow: 'rgb(255, 205, 86)',
    green: 'rgb(75, 192, 192)',
    blue: 'rgb(54, 162, 235)',
    purple: 'rgb(153, 102, 255)',
    grey: 'rgb(201, 203, 207)'
};

const pastelColors = [
    '#84b6f4', // Light Blue
    '#fdfd96', // Pastel Yellow
    '#fdcae1', // Light Pink
    '#ff6961', // Light Red
    '#77dd77', // Light Green
    '#ffb347'  // Light Orange
];

let myChart;
const canvas = document.getElementById('canvas')


function interpolateRgb(color1, color2, percentage) {
    percentage = Math.max(0, Math.min(1, percentage));

    const extractRgb = (color) => {
        const result = color.match(/rgb\((\d+), (\d+), (\d+)\)/);
        return {
            r: parseInt(result[1], 10),
            g: parseInt(result[2], 10),
            b: parseInt(result[3], 10)
        };
    };

    const rgb1 = extractRgb(color1);
    const rgb2 = extractRgb(color2);

    const r = Math.round(rgb1.r * (1 - percentage) + rgb2.r * percentage);
    const g = Math.round(rgb1.g * (1 - percentage) + rgb2.g * percentage);
    const b = Math.round(rgb1.b * (1 - percentage) + rgb2.b * percentage);

    return `rgb(${r}, ${g}, ${b})`;
}

function transparentize(color, alpha) {
    if (color[color.length - 1] === ')')
        return color.replace(')', ', ' + alpha + ')').replace('rgb', 'rgba');

    alpha = Math.max(0, Math.min(1, alpha));

    const hexToRgb = (hex) => {
        hex = hex.replace('#', '');
        return {
            r: parseInt(hex.substring(0, 2), 16),
            g: parseInt(hex.substring(2, 4), 16),
            b: parseInt(hex.substring(4, 6), 16)
        };
    };

    const rgb = hexToRgb(color);

    return `rgba(${rgb.r}, ${rgb.g}, ${rgb.b}, ${alpha})`;
}

function darkenColor(color, percent) {
    percent = Math.max(0, Math.min(1, percent));

    const hexToRgb = (hex) => {
        hex = hex.replace('#', '');
        return {
            r: parseInt(hex.substring(0, 2), 16),
            g: parseInt(hex.substring(2, 4), 16),
            b: parseInt(hex.substring(4, 6), 16)
        };
    };

    const rgbToHex = (r, g, b) => {
        const toHex = (component) => component.toString(16).padStart(2, '0');
        return `#${toHex(r)}${toHex(g)}${toHex(b)}`;
    };

    const rgb = hexToRgb(color);

    const r = Math.round(rgb.r * (1 - percent));
    const g = Math.round(rgb.g * (1 - percent));
    const b = Math.round(rgb.b * (1 - percent));

    return rgbToHex(r, g, b);
}

function handleHover(evt, item, legend) {
    legend.chart.data.datasets[0].backgroundColor.forEach((color, index, colors) => {
        colors[index] = index === item.index || color.length === 9 ? color : color + '4D';
    });
    legend.chart.update();
}

function handleLeave(evt, item, legend) {
    legend.chart.data.datasets[0].backgroundColor.forEach((color, index, colors) => {
        colors[index] = color.length === 9 ? color.slice(0, -2) : color;
    });
    legend.chart.update();
}

function pie(dataset, labels, label) {
    if (myChart != undefined)
        myChart.destroy();

    const darkenPercent = 0.4;
    const darkenedColors = pastelColors.map(color => darkenColor(color, darkenPercent));

    const data = {
        labels: labels,
        datasets: [{
            label: label,
            data: dataset,
            backgroundColor: pastelColors,
            hoverOffset: 50,
            offset: 20,
            borderColor: darkenedColors,
            clip: 50,
            radius: '85%',
            borderWidth: 2
        }]
    };

    myChart = new Chart(canvas, {
        type: 'pie',
        data: data,
        options: {
            animation: {
                animateScale: true
            },
            plugins: {
                legend: {
                    onHover: handleHover,
                    onLeave: handleLeave
                }
            }
        }
    })
}

function bar(dataset, labels, label) {
    if (myChart != undefined)
        myChart.destroy();

    let max = -1;
    for (let i = 0; i < dataset.length; i++) {
        max = Math.max(max, dataset[i])
    }


    const data = {
        labels: labels,
        datasets: [{
            label: ' ' + label,
            data: dataset,
            borderWidth: 2,
            borderRadius: 5,
            borderSkipped: false,
        }]
    };

    const config = {
        type: 'bar',
        data: data,
        options: {
            responsive: true,
            plugins: {
                legend: {
                    display: false
                }
            },
            scales: {
                x: {
                    stacked: true,
                    grid: {
                        display: false
                    }
                },
                y: {
                    beginAtZero: true,
                    stacked: true,
                    grid: {
                        display: false
                    }
                }
            },
            elements: {
                bar: {
                    borderColor: (ctx) => interpolateRgb(CHART_COLORS.red, CHART_COLORS.yellow, ctx.dataset.data[ctx.dataIndex] / max),
                    backgroundColor: (ctx) => transparentize(interpolateRgb(CHART_COLORS.red, CHART_COLORS.yellow, ctx.dataset.data[ctx.dataIndex] / max), 0.5),
                    hoverBackgroundColor: (ctx) => interpolateRgb(CHART_COLORS.red, CHART_COLORS.yellow, ctx.dataset.data[ctx.dataIndex] / max),
                }
            }
        }
    };

    myChart = new Chart(canvas, config);
}

function line(dataset, labels, label) {
    if (myChart != undefined)
        myChart.destroy();

    const data = {
        labels: labels,
        datasets: [
            {
                label: ' ' + label,
                data: dataset,
                borderColor: CHART_COLORS.red,
                backgroundColor: transparentize(CHART_COLORS.red, 0.5),
                pointStyle: 'circle',
                pointRadius: 8,
                tension: 0.4,
                cubicInterpolationMode: 'monotone',
                pointHoverRadius: 15
            }
        ]
    };

    const config = {
        type: 'line',
        data: data,
        options: {
            responsive: true,
            plugins: {
                legend: {
                    display: false,
                }
            }
        }
    };

    myChart = new Chart(canvas, config);
}
