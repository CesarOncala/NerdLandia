// Set new default font family and font color to mimic Bootstrap's default styling
Chart.defaults.global.defaultFontFamily = 'Nunito', '-apple-system,system-ui,BlinkMacSystemFont,"Segoe UI",Roboto,"Helvetica Neue",Arial,sans-serif';
Chart.defaults.global.defaultFontColor = '#858796';

// Pie Chart Example
var ctx = document.getElementById("myPieChart");
var myPieChart = new Chart(ctx, {
  type: 'doughnut',
  data: {
    labels: ["Série", "filme","Desenho","Jogo"],
    datasets: [{
      data: [55, 30,60,40],
     
      backgroundColor: [
        'rgb(255, 99, 132)',
        'rgb(50,205, 50)',
        'rgb(255, 205, 86)',
        'rgb(123, 104, 238)'

      ],
      hoverOffset: 4
    }],
  },
  options: {
    maintainAspectRatio: false,
    tooltips: {
      backgroundColor: "rgb(255,255,255)",
      bodyFontColor: "#858796",
      borderColor: '#dddfeb',
      borderWidth: 1,
      xPadding: 15,
      yPadding: 15,
      displayColors: false,
      caretPadding: 10,
    },
    
    cutoutPercentage: 80,
  },
});
