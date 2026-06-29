import pybamm
import matplotlib
matplotlib.use('TkAgg')  # Use interactive backend
import matplotlib.pyplot as plt

# Load DFN model
model = pybamm.lithium_ion.DFN()

# NMC battery parameters
param = pybamm.ParameterValues("Chen2020")

# Define charge/discharge experiment
experiment = pybamm.Experiment([
    "Discharge at 1C until 2.5 V",
    "Rest for 10 minutes",
    "Charge at 1C until 4.2 V",
    "Rest for 10 minutes",
])

# Run simulation
sim = pybamm.Simulation(model, parameter_values=param, experiment=experiment)
sim.solve()

# Plot and save as image
sim.plot(show=False)
plt.savefig("/home/farzam/Desktop/ATC_REMANE/battery_result.png", dpi=150, bbox_inches='tight')
print("✅ Plot saved to Desktop/ATC_REMANE/battery_result.png")

# Load DFN model (industry standard for Li-Ion like ATC uses)
model = pybamm.lithium_ion.DFN(import pybamm
import matplotlib
matplotlib.use('TkAgg')  # Use interactive backend
import matplotlib.pyplot as plt

# Load DFN model
model = pybamm.lithium_ion.DFN()

# NMC battery parameters
param = pybamm.ParameterValues("Chen2020")

# Define charge/discharge experiment
experiment = pybamm.Experiment([
    "Discharge at 1C until 2.5 V",
    "Rest for 10 minutes",
    "Charge at 1C until 4.2 V",
    "Rest for 10 minutes",
])

# Run simulation
sim = pybamm.Simulation(model, parameter_values=param, experiment=experiment)
sim.solve()

# Plot and save as image
sim.plot(show=False)
plt.savefig("/home/farzam/Desktop/ATC_REMANE/battery_result.png", dpi=150, bbox_inches='tight')
print("✅ Plot saved to Desktop/ATC_REMANE/battery_result.png")# NMC battery parameters (Chen 2020 - widely used benchmark)
param = pybamm.ParameterValues("Chen2020")

# Define charge/discharge experiment
experiment = pybamm.Experiment([
    "Discharge at 1C until 2.5 V",
    "Rest for 10 minutes",
    "Charge at 1C until 4.2 V",
    "Rest for 10 minutes",
])

# Run simulation
sim = pybamm.Simulation(model, parameter_values=param, experiment=experiment)
sim.solve()

# Plot results
sim.plot()
import pybamm
import matplotlib
matplotlib.use('TkAgg')  # Use interactive backend
import matplotlib.pyplot as plt

# Load DFN model
model = pybamm.lithium_ion.DFN()

# NMC battery parameters
param = pybamm.ParameterValues("Chen2020")

# Define charge/discharge experiment
experiment = pybamm.Experiment([
    "Discharge at 1C until 2.5 V",
    "Rest for 10 minutes",
    "Charge at 1C until 4.2 V",
    "Rest for 10 minutes",
])

# Run simulation
sim = pybamm.Simulation(model, parameter_values=param, experiment=experiment)
sim.solve()

# Plot and save as image
sim.plot(show=False)
plt.savefig("/home/farzam/Desktop/ATC_REMANE/battery_result.png", dpi=150, bbox_inches='tight')
print("✅ Plot saved to Desktop/ATC_REMANE/battery_result.png")
