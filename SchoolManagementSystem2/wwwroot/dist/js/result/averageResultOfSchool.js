$(document).ready(function () {
    $.ajax({
        url: '/Home/GetGraphData',
        data: {},
        type: "GET",
        success: function (data) {
            // 10th, 12th Average Result Chart Bar Graph
            var salesChartCanvas = document.getElementById('revenue-chart-canvas').getContext('2d')

            var salesChartData = {
                labels: data.averageResult.year,
                datasets: [
                    {
                        label: '10th Result',
                        backgroundColor: 'rgba(60,141,188,0.9)',
                        borderColor: 'rgba(60,141,188,0.8)',
                        pointRadius: false,
                        pointColor: '#3b8bba',
                        pointStrokeColor: 'rgba(60,141,188,1)',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(60,141,188,1)',
                        data: data.averageResult.averageTenthPassStudent
                    },
                    {
                        label: '12th Result',
                        backgroundColor: 'rgba(210, 214, 222, 1)',
                        borderColor: 'rgba(210, 214, 222, 1)',
                        pointRadius: false,
                        pointColor: 'rgba(210, 214, 222, 1)',
                        pointStrokeColor: '#c1c7d1',
                        pointHighlightFill: '#fff',
                        pointHighlightStroke: 'rgba(220,220,220,1)',
                        data: data.averageResult.averageTwelvethPassStudent,
                    }
                ]
            }
            var salesChartOptions = {
                maintainAspectRatio: false,
                responsive: true,
                legend: {
                    display: false
                },
                scales: {
                    xAxes: [{
                        gridLines: {
                            display: false
                        }
                    }],
                    yAxes: [{
                        gridLines: {
                            display: false
                        }
                    }]
                }
            }
            var salesChart = new Chart(salesChartCanvas, { // lgtm[js/unused-local-variable]
                type: 'line',
                data: salesChartData,
                options: salesChartOptions
            })





            // Donut Chart
            var pieChartCanvas = $('#sales-chart-canvas').get(0).getContext('2d')
            var pieData = {
                labels: [
                    '10th in 2021',
                    '10th in 2022',
                ],
                datasets: [
                    {
                        data: data.averageResult.averageTenthPassStudent,
                        backgroundColor: ['#f56954', '#00a65a', '#f39c12']
                    }
                ]
            }
            var pieOptions = {
                legend: {
                    display: false
                },
                maintainAspectRatio: false,
                responsive: true
            }
            // Create pie or douhnut chart
            // You can switch between pie and douhnut using the method below.
            // eslint-disable-next-line no-unused-vars
            var pieChart = new Chart(pieChartCanvas, { // lgtm[js/unused-local-variable]
                type: 'doughnut',
                data: pieData,
                options: pieOptions
            })


                
        },
        error: function (error) {
            console.log(`Error ${error}`);
        }
    });

})

    







